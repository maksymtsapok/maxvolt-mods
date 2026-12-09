# MaxVolt Mods: adapt the mod loader to a new version of Esports Manager 2026.
#
# MaxVolt.cmd runs this script when the game was updated and the MaxVolt update is not out yet.
# It makes new interop assemblies (the bridge between mods and the game code) with the same tools
# the author uses by hand: Cpp2IL reads the game, Il2CppInterop writes the bridge.
#
# Safety rules:
#   * everything is made in a work folder first; BepInEx\interop is replaced only when the new one is complete;
#   * the old BepInEx\interop is kept as BepInEx\MaxVolt\interop_previous;
#   * nothing is downloaded: all tools come with the hub (folder "regen" next to this script);
#   * exit code 0 = done, the game may start with mods; anything else = start without mods.
#
# Typical problems: a slow PC (the window shows it is working), too little disk space (checked first),
# an antivirus blocking the tools (the tool fails, exit code 1, the game starts without mods).

param(
    [Parameter(Mandatory = $true)][string]$Game,    # game folder
    [Parameter(Mandatory = $true)][string]$State,   # BepInEx\MaxVolt
    [Parameter(Mandatory = $true)][string]$Have     # MD5 of the new GameAssembly.dll
)

$ErrorActionPreference = 'Stop'
# full paths without a trailing \ : a path ending in \ before a closing quote breaks the tools' arguments
$Game = (Resolve-Path -LiteralPath $Game).Path.TrimEnd('\')
$State = (Resolve-Path -LiteralPath $State).Path.TrimEnd('\')
$Tools = $PSScriptRoot
$Log = Join-Path $State 'launcher.log'
$Work = Join-Path $State 'regen_work'
$Interop = Join-Path $Game 'BepInEx\interop'
$Previous = Join-Path $State 'interop_previous'
$ToolTimeoutSeconds = 15 * 60

function Write-Log([string]$text) {
    Add-Content -Path $Log -Value ("  regen: " + $text) -Encoding ascii
}

# ---------- the window ----------
# A small light window, so the player knows the game is not frozen.
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
[System.Windows.Forms.Application]::EnableVisualStyles()   # without it the moving progress bar stays empty
$form = New-Object System.Windows.Forms.Form
$form.Text = 'MaxVolt Mods'
$form.Width = 460
$form.Height = 170
$form.StartPosition = 'CenterScreen'
$form.FormBorderStyle = 'FixedDialog'
$form.MaximizeBox = $false
$form.MinimizeBox = $true
$form.TopMost = $true
$form.BackColor = [System.Drawing.Color]::White
$label = New-Object System.Windows.Forms.Label
$label.Text = "Esports Manager 2026 was updated.`nMaxVolt Mods is adapting to the new version.`nThis happens once and takes 1-3 minutes, then the game starts."
$label.Font = New-Object System.Drawing.Font('Segoe UI', 10)
$label.ForeColor = [System.Drawing.Color]::FromArgb(40, 40, 40)
$label.SetBounds(20, 15, 410, 65)
$form.Controls.Add($label)
$bar = New-Object System.Windows.Forms.ProgressBar
$bar.Style = 'Marquee'
$bar.MarqueeAnimationSpeed = 30
$bar.SetBounds(20, 90, 405, 18)
$form.Controls.Add($bar)
$form.Show()
[System.Windows.Forms.Application]::DoEvents()

# Runs one tool, keeps the window alive while it works. Returns the exit code (-1 = too slow, stopped).
function Invoke-Tool([string]$name, [string[]]$arguments) {
    $out = Join-Path $Work "$name.log"
    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = Join-Path $Tools 'dotnet\dotnet.exe'
    # each argument in quotes: paths contain spaces, brackets and & (Program Files (x86), etc.)
    $psi.Arguments = ($arguments | ForEach-Object { '"' + $_ + '"' }) -join ' '
    $psi.UseShellExecute = $false
    $psi.CreateNoWindow = $true
    $psi.RedirectStandardOutput = $true
    $psi.RedirectStandardError = $true
    # only the .NET that comes with the hub, never one installed on the PC
    $psi.EnvironmentVariables['DOTNET_ROOT'] = Join-Path $Tools 'dotnet'
    $psi.EnvironmentVariables['DOTNET_MULTILEVEL_LOOKUP'] = '0'
    $psi.EnvironmentVariables['DOTNET_ROLL_FORWARD'] = 'LatestMajor'
    $psi.EnvironmentVariables['DOTNET_CLI_TELEMETRY_OPTOUT'] = '1'
    $p = [System.Diagnostics.Process]::Start($psi)
    # read the output in the background, otherwise a full pipe can block the tool
    $stdout = $p.StandardOutput.ReadToEndAsync()
    $stderr = $p.StandardError.ReadToEndAsync()
    $started = Get-Date
    while (-not $p.HasExited) {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 100
        if (((Get-Date) - $started).TotalSeconds -gt $ToolTimeoutSeconds) {
            try { $p.Kill() } catch { }
            Write-Log "$name took longer than $ToolTimeoutSeconds s, stopped"
            return -1
        }
    }
    Set-Content -Path $out -Value ($stdout.Result + "`n" + $stderr.Result) -Encoding utf8
    Write-Log ("$name finished with code " + $p.ExitCode + " in " + [int]((Get-Date) - $started).TotalSeconds + " s")
    return $p.ExitCode
}

$code = 1
try {
    Write-Log "started for GameAssembly $Have"

    # 1. disk space: the work folder needs about 300 MB, the new interop about 200 MB
    $drive = New-Object System.IO.DriveInfo((Resolve-Path $Game).Path.Substring(0, 1))
    if ($drive.AvailableFreeSpace -lt 1GB) { throw "less than 1 GB free on drive $($drive.Name)" }

    # 2. a clean work folder
    if (Test-Path $Work) { Remove-Item $Work -Recurse -Force }
    New-Item -ItemType Directory -Path $Work | Out-Null
    $dummy = Join-Path $Work 'dummy'
    $newInterop = Join-Path $Work 'interop'

    # 3. Cpp2IL: reads GameAssembly.dll + metadata and writes empty "dummy" assemblies
    $c = Invoke-Tool 'cpp2il' @((Join-Path $Tools 'cpp2il\Cpp2IL.dll'), '--game-path', $Game, '--exe-name', 'EsportsManager',
        '--use-processor', 'attributeinjector', '--output-as', 'dll_default', '--output-to', $dummy)
    if ($c -ne 0) { throw "Cpp2IL failed ($c)" }

    # 4. Il2CppInterop: turns the dummy assemblies into the interop the mods use
    $c = Invoke-Tool 'interop' @((Join-Path $Tools 'interop\Il2CppInterop.CLI.dll'), 'generate', '--input', $dummy, '--output', $newInterop,
        '--unity', (Join-Path $Tools 'unity-libs'), '--game-assembly', (Join-Path $Game 'GameAssembly.dll'))
    if ($c -ne 0) { throw "Il2CppInterop failed ($c)" }

    # 5. a quick check of the result: the files every mod needs must be there
    foreach ($f in 'EsportsManager.dll', 'Il2Cppmscorlib.dll', 'UnityEngine.CoreModule.dll') {
        if (-not (Test-Path (Join-Path $newInterop $f))) { throw "the new interop has no $f" }
    }
    $count = (Get-ChildItem $newInterop -Filter *.dll).Count
    if ($count -lt 100) { throw "the new interop has only $count files" }

    # 6. swap: old interop -> interop_previous, new one -> BepInEx\interop. If the second move fails, put the old one back.
    if (Test-Path $Previous) { Remove-Item $Previous -Recurse -Force }
    Move-Item $Interop $Previous
    try { Move-Item $newInterop $Interop }
    catch {
        Move-Item $Previous $Interop
        throw "could not put the new interop in place: $($_.Exception.Message)"
    }

    # 7. tell the launcher and the hub that the loader now fits this game build,
    #    and that the first start with it must be watched (MaxVolt.cmd checks it on the next start)
    Set-Content -Path (Join-Path $State 'game-build.txt') -Value $Have -NoNewline -Encoding ascii
    Set-Content -Path (Join-Path $State 'autofix-pending.txt') -Value $Have -NoNewline -Encoding ascii
    Remove-Item $Work -Recurse -Force -ErrorAction SilentlyContinue
    Write-Log "done: $count interop files, previous interop kept in interop_previous"
    $code = 0
}
catch {
    Write-Log ("failed: " + $_.Exception.Message)
    $code = 1
}
finally {
    # the work folder is not needed after success or failure (about 300 MB)
    if (Test-Path $Work) { Remove-Item $Work -Recurse -Force -ErrorAction SilentlyContinue }
    $form.Close()
}
exit $code
