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

:hub
if not exist "%GAME%BepInEx\plugins\MaxVolt" mkdir "%GAME%BepInEx\plugins\MaxVolt" >nul 2>&1
copy /Y "%SRC%hub\MaxVolt.Hub.dll" "%GAME%BepInEx\plugins\MaxVolt\MaxVolt.Hub.dll" >>"%LOG%" 2>&1

rem --- game version guard ---
rem The loader fits one exact build of the game: on any other build the game crashes on start.
rem game-build.txt = MD5 of the GameAssembly.dll the loader was made for. If the game has another one
rem (the game was updated, the MaxVolt update is not out yet), this start goes without mods. No files are changed,
rem so mods come back on their own with the next MaxVolt update.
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
if /i "%HAVE%"=="%WANT%" (
    >>"%LOG%" echo game version ok
    goto start
)
>>"%LOG%" echo the game was updated: %HAVE%, loader made for %WANT% - starting WITHOUT mods until MaxVolt Mods is updated
rem the mod loader (winhttp.dll) sees this variable and stays off for this start only
set "DOORSTOP_DISABLE=1"

:start
start "" %*
exit /b 0
