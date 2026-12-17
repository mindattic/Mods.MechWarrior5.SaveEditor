@echo off
rem Builds MW5 Save Editor, installs it to <Release folder>\Mods.MechWarrior5.SaveEditor and makes its desktop icon (run.ps1).
rem Menu (MAT-T564, MAT-T702): [1] Run starts the installed copy (installing it first if it isn't there);
rem [2] Redeploy builds and installs it if its sources changed (what /release does) and starts nothing;
rem [3] Exit (Q or X too); 21 = Redeploy, then Run.
set "APPS="
for /f "usebackq delims=" %%p in (`powershell -NoProfile -ExecutionPolicy Bypass -Command ". '%~dp0..\mindattic-agent-standard\shared\paths.ps1'; Get-MindAtticRelease"`) do set "APPS=%%p"
set "APP_EXE=%APPS%\Mods.MechWarrior5.SaveEditor\MW5SaveEditor.exe"
echo.
echo   MW5 Save Editor
echo     [1] Run       Start the installed copy
echo     [2] Redeploy  Build Release and install it (what /release does)
echo     [3] Exit
echo     21 = Redeploy, then Run.
echo.
:menu
set "PICK="
set /p "PICK=  Choose: "
if not defined PICK exit /b 0
set "PICK=%PICK: =%"
if not defined PICK exit /b 0
set "PICK=%PICK:[=%"
set "PICK=%PICK:]=%"
if not defined PICK exit /b 0
if "%PICK%"=="1" goto run
if "%PICK%"=="2" goto release
if "%PICK%"=="21" goto releaserun
if "%PICK%"=="12" goto releaserun
if "%PICK%"=="3" exit /b 0
if /i "%PICK%"=="q" exit /b 0
if /i "%PICK%"=="x" exit /b 0
echo   Pick 1, 2, 21 or 3.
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
