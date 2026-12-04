@echo off
rem Builds MW5 Save Editor, installs it to <Release folder>\Mods.MechWarrior5.SaveEditor and makes its desktop icon (run.ps1).
rem Menu (MAT-T564): 1) Release builds and installs it if its sources changed (what /release does) and starts nothing;
rem 2) Run starts the installed copy (installing it first if it isn't there); 3) Quit (Q too); 12 = Release, then Run.
set "APPS="
for /f "usebackq delims=" %%p in (`powershell -NoProfile -ExecutionPolicy Bypass -Command ". '%~dp0..\mindattic-agent-standard\shared\paths.ps1'; Get-MindAtticRelease"`) do set "APPS=%%p"
set "APP_EXE=%APPS%\Mods.MechWarrior5.SaveEditor\MW5SaveEditor.exe"
echo.
echo   MW5 Save Editor
echo     1^) Release  Build Release and install it (what /release does)
echo     2^) Run      Start the installed copy
echo     3^) Quit
echo     12 = Release, then Run.
echo.
:menu
set "PICK="
set /p "PICK=  Choose: "
if not defined PICK exit /b 0
set "PICK=%PICK: =%"
if not defined PICK exit /b 0
if "%PICK%"=="1" goto release
if "%PICK%"=="2" goto run
if "%PICK%"=="12" goto releaserun
if "%PICK%"=="21" goto releaserun
if "%PICK%"=="3" exit /b 0
if /i "%PICK%"=="q" exit /b 0
echo   Pick 1, 2, 12 or 3.
goto menu
:release
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0run.ps1" %*
if errorlevel 1 (
    echo Release failed.
    pause
    exit /b 1
)
exit /b 0
:releaserun
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0run.ps1" -Launch %*
if errorlevel 1 (
    echo Release failed.
    if exist "%APP_EXE%" (
        echo Opening the installed copy.
        start "" "%APP_EXE%"
    )
    pause
)
exit /b 0
:run
if not exist "%APP_EXE%" (
    echo MW5 Save Editor is not installed yet - deploying it first.
    goto releaserun
)
start "" "%APP_EXE%"
exit /b 0
