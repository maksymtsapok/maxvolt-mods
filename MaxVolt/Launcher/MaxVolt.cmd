@echo off
rem MaxVolt Mods launcher for Esports Manager 2026.
rem Steam launch options:  "..\..\workshop\content\2749950\<hub id>\MaxVolt.cmd" %command%
rem Before every start it installs / updates the mod loader (BepInEx) and the MaxVolt hub, then starts the game.
rem The game always starts, even if something here fails.
setlocal EnableExtensions
set "SRC=%~dp0"
set "GAME="
for %%I in (%1) do set "GAME=%%~dpI"
if not defined GAME goto start
if not exist "%GAME%EsportsManager.exe" goto start

set "STATE=%GAME%BepInEx\MaxVolt"
if not exist "%STATE%" mkdir "%STATE%" >nul 2>&1
set "LOG=%STATE%\launcher.log"
rem keep the log of the previous start: if something went wrong then, its reason stays readable
if exist "%LOG%" copy /Y "%LOG%" "%STATE%\launcher.prev.log" >nul 2>&1
>"%LOG%" echo [%date% %time%] MaxVolt launcher, game: %GAME%

set "KITVER="
if exist "%SRC%kit-version.txt" set /p KITVER=<"%SRC%kit-version.txt"
set "MARK=%STATE%\kit-version.txt"
set "OLDVER="
if exist "%MARK%" set /p OLDVER=<"%MARK%"

if exist "%GAME%BepInEx\core\BepInEx.Unity.IL2CPP.dll" (
    if not defined OLDVER (
        >>"%LOG%" echo BepInEx from another mod found - left as it is
        goto hub
    )
    if "%OLDVER%"=="%KITVER%" (
        >>"%LOG%" echo loader up to date: %KITVER%
        goto hub
    )
    >>"%LOG%" echo updating loader %OLDVER% -^> %KITVER%
    rem keep the player's settings: BepInEx.cfg and doorstop_config.ini are not overwritten on update
    robocopy "%SRC%kit" "%GAME%." /E /R:1 /W:1 /XF BepInEx.cfg doorstop_config.ini /NJH /NJS /NFL /NDL /NP >>"%LOG%"
) else (
    >>"%LOG%" echo first install of the loader %KITVER%
    robocopy "%SRC%kit" "%GAME%." /E /R:1 /W:1 /NJH /NJS /NFL /NDL /NP >>"%LOG%"
)
if %ERRORLEVEL% LSS 8 (>"%MARK%" echo %KITVER%) else (>>"%LOG%" echo loader copy failed: %ERRORLEVEL%)
rem a new loader from the MaxVolt update replaces any automatic repair: forget its notes
del "%STATE%\autofix-failed.txt" "%STATE%\autofix-pending.txt" "%STATE%\autofix-tried.txt" >nul 2>&1

:hub
if not exist "%GAME%BepInEx\plugins\MaxVolt" mkdir "%GAME%BepInEx\plugins\MaxVolt" >nul 2>&1
copy /Y "%SRC%hub\MaxVolt.Hub.dll" "%GAME%BepInEx\plugins\MaxVolt\MaxVolt.Hub.dll" >>"%LOG%" 2>&1

rem --- game version guard and automatic repair ---
rem The loader fits one exact build of the game: on any other build the game crashes on start.
rem game-build.txt = MD5 of the GameAssembly.dll the loader was made for. If the game has another one
rem (the game was updated, the MaxVolt update is not out yet), regen\regen.ps1 adapts the loader to it once
rem (about a minute, a small window shows it). It runs only when the Unity engine of the game is the same as
rem the loader was made for (unity-build.txt), because the loader itself is patched for that Unity version.
rem If the repair fails, or the first start after it does not reach the mod loader, the game starts without mods.
rem The next start tries once more; after a second failure there are no new attempts until the MaxVolt update is out.
rem Only for our own loader (kit-version.txt is there). If the MD5 can't be read, the game starts with mods as usual.
if not exist "%MARK%" goto start
set "WANT="
if exist "%STATE%\game-build.txt" set /p WANT=<"%STATE%\game-build.txt"
if not defined WANT goto start
set "HAVE="
pushd "%GAME%"
rem certutil prints three lines, findstr keeps only the one with the MD5
for /f "delims=" %%H in ('certutil -hashfile GameAssembly.dll MD5 2^>nul ^| findstr /r /i /c:"^[0-9a-f][0-9a-f ]*$"') do set "HAVE=%%H"
popd
if not defined HAVE (
    >>"%LOG%" echo game version check skipped: no MD5
    goto start
)
set "HAVE=%HAVE: =%"

rem a repair that already failed twice for this game build: no new attempt
set "FAILED="
if exist "%STATE%\autofix-failed.txt" set /p FAILED=<"%STATE%\autofix-failed.txt"
if /i "%FAILED%"=="%HAVE%" (
    >>"%LOG%" echo the automatic repair did not work for this game version - starting WITHOUT mods until MaxVolt Mods is updated
    goto nomods
)

rem the first start after a repair: did the mod loader come up that time?
set "PENDING="
if exist "%STATE%\autofix-pending.txt" set /p PENDING=<"%STATE%\autofix-pending.txt"
if not defined PENDING goto compare
del "%STATE%\autofix-pending.txt" >nul 2>&1
if /i not "%PENDING%"=="%HAVE%" goto compare
findstr /c:"Chainloader startup complete" "%GAME%BepInEx\LogOutput.log" >nul 2>&1
if not errorlevel 1 (
    >>"%LOG%" echo the first start after the automatic repair went well
    del "%STATE%\autofix-tried.txt" >nul 2>&1
    goto compare
)
rem the mod loader did not come up: game-build.txt no longer matches, so the next start repairs again
>"%STATE%\game-build.txt" echo retry
call :attemptfailed "the first start after the automatic repair failed"
goto nomods

:compare
if /i "%HAVE%"=="%WANT%" (
    >>"%LOG%" echo game version ok
    goto start
)
>>"%LOG%" echo the game was updated: %HAVE%, loader made for %WANT%

rem unity-build.txt is read from this item's own kit folder: Steam keeps it current, while the copy in the
rem game folder only appears when the loader itself is updated
set "UWANT="
if exist "%SRC%kit\BepInEx\MaxVolt\unity-build.txt" set /p UWANT=<"%SRC%kit\BepInEx\MaxVolt\unity-build.txt"
set "UHAVE="
pushd "%GAME%"
for /f "delims=" %%H in ('certutil -hashfile UnityPlayer.dll MD5 2^>nul ^| findstr /r /i /c:"^[0-9a-f][0-9a-f ]*$"') do set "UHAVE=%%H"
popd
if defined UHAVE set "UHAVE=%UHAVE: =%"
if not defined UWANT goto norepair
if /i not "%UHAVE%"=="%UWANT%" goto norepair
if not exist "%SRC%regen\regen.ps1" goto norepair

>>"%LOG%" echo starting the automatic repair
rem regen.lock stays open (stream 9) while the repair runs. A second start of the game at the same time
rem can't open it, so it doesn't run a second repair next to the first one: it just exits, the first one
rem starts the game. Windows closes the file by itself if this window is closed, so no lock is ever left.
set "LOCKED="
set "RC=1"
2>nul (
    9>"%STATE%\regen.lock" (
        set "LOCKED=1"
        powershell -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File "%SRC%regen\regen.ps1" -Game "%GAME%." -State "%STATE%" -Have "%HAVE%"
        if errorlevel 1 (set "RC=1") else (set "RC=0")
    )
)
if not defined LOCKED (
    >>"%LOG%" echo another start of the game is already adapting MaxVolt Mods - this one exits
    exit /b 0
)
if "%RC%"=="1" (
    call :attemptfailed "the automatic repair failed"
    goto nomods
)
rem the log of an older start may already say "Chainloader startup complete": remove it, so the check at the
rem next start reads only what this start writes
del "%GAME%BepInEx\LogOutput.log" >nul 2>&1
>>"%LOG%" echo the automatic repair is done - starting with mods
goto start

:norepair
>>"%LOG%" echo no automatic repair: another Unity version or no repair tools - starting WITHOUT mods until MaxVolt Mods is updated
:nomods
rem the mod loader (winhttp.dll) sees this variable and stays off for this start only
set "DOORSTOP_DISABLE=1"

:start
start "" %*
exit /b 0

rem --- one failed attempt of the automatic repair for this game build ---
rem The first failure leaves one more attempt for the next start (a closed window or a one-off error
rem shouldn't cost the mods), the second failure stops the attempts until the MaxVolt update is out.
:attemptfailed
set "TRIED="
if exist "%STATE%\autofix-tried.txt" set /p TRIED=<"%STATE%\autofix-tried.txt"
if /i "%TRIED%"=="%HAVE%" (
    >"%STATE%\autofix-failed.txt" echo %HAVE%
    >>"%LOG%" echo %~1 again - starting WITHOUT mods, no more attempts until MaxVolt Mods is updated
) else (
    >"%STATE%\autofix-tried.txt" echo %HAVE%
    >>"%LOG%" echo %~1 - starting WITHOUT mods this time, one more attempt at the next start
)
exit /b 0
