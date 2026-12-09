# Builds the release packages of MaxVolt Mods and its modules into ..\dist
#   dist\workshop\hub              -> Steam Workshop item "MaxVolt Mods" (launcher + BepInEx kit + hub)
#   dist\workshop\<module id>      -> Steam Workshop item of each module (module only)
#   dist\nexus\<Module>-<ver>.zip  -> Nexus archive per module (kit + hub + module), unpack into the game folder
# The BepInEx kit is taken from the working install in the game folder (patched Il2CppInterop + pre-generated interop).
param([string]$Game = "C:\Program Files (x86)\Steam\steamapps\common\Esports Manager 2026")
$ErrorActionPreference = "Stop"
$Root = (Resolve-Path "$PSScriptRoot\..").Path            # ...\EM26Assistant\MaxVolt
$Mods = (Resolve-Path "$Root\..").Path                     # ...\EM26Assistant
$Dist = "$Root\dist"

# id = module folder (BepInEx\MaxVolt\modules\<id>, dist\workshop\<id>); Name = archive name
$Modules = @(
    @{ id = "autosponsors"; Name = "AutoSponsors"; Proj = "$Mods\AutoSponsors\AutoSponsors.csproj"; Dll = "MaxVolt.AutoSponsors.dll" },
    @{ id = "rewind";       Name = "Rewind";       Proj = "$Mods\Rewind\src\Rewind.csproj";       Dll = "MaxVolt.Rewind.dll" },
    # Player Forge also ships the background-removal runtime and model in a "cutout" folder
    @{ id = "playerforge";  Name = "PlayerForge";  Proj = "$Mods\PlayerForge\src\PlayerForge.csproj"; Dll = "MaxVolt.PlayerForge.dll"; Extra = "cutout" },
    @{ id = "autoinbox";    Name = "AutoInbox";    Proj = "$Mods\AutoInbox\AutoInbox.csproj";       Dll = "MaxVolt.AutoInbox.dll" },
    @{ id = "cashmenu";     Name = "CashMenu";     Proj = "$Mods\CashMenu\src\CashMenu.csproj";     Dll = "MaxVolt.CashMenu.dll" }
)

# 1. Release builds (no dev hotkeys, no DEVDUMP / DEVTEST code)
dotnet build "$Root\Hub\MaxVolt.Hub.csproj" -c Release -nologo -v q | Out-Null
if ($LASTEXITCODE -ne 0) { throw "hub build failed" }
foreach ($m in $Modules) {
    dotnet build $m.Proj -c Release -nologo -v q | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "$($m.Name) build failed" }
    $m.Out = Join-Path (Split-Path $m.Proj) "bin\Release\net6.0"
}
$HubDll = "$Root\Hub\bin\Release\net6.0\MaxVolt.Hub.dll"
$Catalog = "$Root\Hub\catalog.json"   # list of published mods for the hub panel / new-mod notice (tools\make_catalog.py)

if (Test-Path $Dist) { Remove-Item $Dist -Recurse -Force }

# 2. BepInEx kit (mirrors the game folder)
$Kit = "$Dist\workshop\hub\kit"
New-Item -ItemType Directory -Force "$Kit\BepInEx\config" | Out-Null
foreach ($f in "winhttp.dll", ".doorstop_version", "doorstop_config.ini") { Copy-Item "$Game\$f" "$Kit\" -Force }
(Get-Content "$Kit\doorstop_config.ini") -replace '^enabled = .*', 'enabled = true' | Set-Content "$Kit\doorstop_config.ini" -Encoding ascii
robocopy "$Game\dotnet" "$Kit\dotnet" /E /NJH /NJS /NFL /NDL /NP | Out-Null
robocopy "$Game\BepInEx\core" "$Kit\BepInEx\core" /E /NJH /NJS /NFL /NDL /NP | Out-Null
robocopy "$Game\BepInEx\interop" "$Kit\BepInEx\interop" /E /NJH /NJS /NFL /NDL /NP | Out-Null
# player-friendly loader settings: no console window, never try to regenerate interop (Cpp2IL can't read metadata v107)
$cfg = Get-Content "$Game\BepInEx\config\BepInEx.cfg"
$out = @(); $section = ""
foreach ($line in $cfg) {
    if ($line -match '^\[(.+)\]') { $section = $Matches[1] }
    if ($section -eq "Logging.Console" -and $line -match '^Enabled = ') { $line = "Enabled = false" }
    if ($line -match '^UpdateInteropAssemblies = ') { $line = "UpdateInteropAssemblies = false" }
    $out += $line
}
$out | Set-Content "$Kit\BepInEx\config\BepInEx.cfg" -Encoding utf8

$hash = (Get-Content "$Game\BepInEx\interop\assembly-hash.txt" -Raw).Trim()
# 1.0.1: the kit records the game build it was made for; the hub keeps the mods off on any other build
$kitVersion = "1.0.1-$($hash.Substring(0,8))"
New-Item -ItemType Directory -Force "$Kit\BepInEx\MaxVolt" | Out-Null
$gameBuild = (Get-FileHash "$Game\GameAssembly.dll" -Algorithm MD5).Hash.ToLowerInvariant()
Set-Content "$Kit\BepInEx\MaxVolt\game-build.txt" $gameBuild -NoNewline -Encoding ascii
# the Unity engine the kit's patched loader was made for: MaxVolt.cmd repairs the interop by itself only on this one
$unityBuild = (Get-FileHash "$Game\UnityPlayer.dll" -Algorithm MD5).Hash.ToLowerInvariant()
Set-Content "$Kit\BepInEx\MaxVolt\unity-build.txt" $unityBuild -NoNewline -Encoding ascii

# 3. Workshop item: MaxVolt Mods (hub)
$H = "$Dist\workshop\hub"
New-Item -ItemType Directory -Force "$H\hub" | Out-Null
Copy-Item $HubDll, $Catalog "$H\hub\" -Force
robocopy "$Root\Hub\covers" "$H\hub\covers" /E /NJH /NJS /NFL /NDL /NP | Out-Null
Copy-Item "$Root\Launcher\MaxVolt.cmd" "$H\" -Force
# automatic repair after a game update (MaxVolt.cmd -> regen\regen.ps1): the script + the same tools the author uses,
# trimmed to what generation needs: .NET 10 runtime only, Cpp2IL for win-x64, Il2CppInterop.CLI without libclang
$T = "$Mods\toolchain"
$R = "$H\regen"
New-Item -ItemType Directory -Force "$R\dotnet\host", "$R\dotnet\shared\Microsoft.NETCore.App", "$R\cpp2il\runtimes", "$R\interop" | Out-Null
Copy-Item "$Root\Launcher\regen\regen.ps1" "$R\" -Force
Copy-Item "$T\dotnet10\dotnet.exe", "$T\dotnet10\LICENSE.txt", "$T\dotnet10\ThirdPartyNotices.txt" "$R\dotnet\" -Force
robocopy "$T\dotnet10\host\fxr" "$R\dotnet\host\fxr" /E /NJH /NJS /NFL /NDL /NP | Out-Null
$netRuntime = Get-ChildItem "$T\dotnet10\shared\Microsoft.NETCore.App" -Directory | Sort-Object Name | Select-Object -Last 1
robocopy $netRuntime.FullName "$R\dotnet\shared\Microsoft.NETCore.App\$($netRuntime.Name)" /E /NJH /NJS /NFL /NDL /NP | Out-Null
Get-ChildItem "$T\cpp2il" -File | Copy-Item -Destination "$R\cpp2il\" -Force
robocopy "$T\cpp2il\runtimes\win-x64" "$R\cpp2il\runtimes\win-x64" /E /NJH /NJS /NFL /NDL /NP | Out-Null
Get-ChildItem "$T\interop_cli" -File | Where-Object { $_.Extension -ne ".xml" } | Copy-Item -Destination "$R\interop\" -Force
# the Unity base libraries for this Unity version (BepInEx would download them; the repair must not download anything)
robocopy "$T\unity-libs" "$R\unity-libs" /E /NJH /NJS /NFL /NDL /NP | Out-Null
foreach ($need in "dotnet\dotnet.exe", "cpp2il\Cpp2IL.dll", "interop\Il2CppInterop.CLI.dll", "unity-libs\UnityEngine.CoreModule.dll") {
    if (-not (Test-Path "$R\$need")) { throw "repair tools: $need is missing" }
}
Set-Content "$H\kit-version.txt" $kitVersion -NoNewline -Encoding ascii
Copy-Item "$Root\licenses" "$H\licenses" -Recurse -Force -ErrorAction SilentlyContinue

function Get-SizeMb($p) { [math]::Round(((Get-ChildItem $p -Recurse -File -Force | Measure-Object Length -Sum).Sum) / 1MB, 1) }
"kit version   : $kitVersion"
"workshop hub  : $(Get-SizeMb $H) MB"

# 4. Workshop item of each module + 5. Nexus archive per module, laid out like the game folder
foreach ($m in $Modules) {
    $W = "$Dist\workshop\$($m.id)"
    New-Item -ItemType Directory -Force $W | Out-Null
    Copy-Item "$($m.Out)\$($m.Dll)", "$($m.Out)\maxvolt.json" $W -Force
    if ($m.Extra) { Copy-Item "$($m.Out)\$($m.Extra)" "$W\$($m.Extra)" -Recurse -Force }

    $version = (Get-Content "$($m.Out)\maxvolt.json" -Raw | ConvertFrom-Json).version
    $N = "$Dist\nexus\stage"
    robocopy $Kit $N /E /NJH /NJS /NFL /NDL /NP | Out-Null
    New-Item -ItemType Directory -Force "$N\BepInEx\plugins\MaxVolt", "$N\BepInEx\MaxVolt\modules\$($m.id)" | Out-Null
    Copy-Item $HubDll, $Catalog "$N\BepInEx\plugins\MaxVolt\" -Force
    robocopy "$Root\Hub\covers" "$N\BepInEx\plugins\MaxVolt\covers" /E /NJH /NJS /NFL /NDL /NP | Out-Null
    Copy-Item "$($m.Out)\$($m.Dll)", "$($m.Out)\maxvolt.json" "$N\BepInEx\MaxVolt\modules\$($m.id)\" -Force
    if ($m.Extra) { Copy-Item "$($m.Out)\$($m.Extra)" "$N\BepInEx\MaxVolt\modules\$($m.id)\$($m.Extra)" -Recurse -Force }
    Copy-Item "$Root\licenses" "$N\BepInEx\MaxVolt\licenses" -Recurse -Force -ErrorAction SilentlyContinue
    $zip = "$Dist\nexus\$($m.Name)-$version.zip"
    Compress-Archive -Path "$N\*" -DestinationPath $zip -CompressionLevel Optimal
    Remove-Item $N -Recurse -Force
    "workshop $($m.id.PadRight(12)): $(Get-SizeMb $W) MB   nexus: $([math]::Round((Get-Item $zip).Length / 1MB, 1)) MB  ($zip)"
}
