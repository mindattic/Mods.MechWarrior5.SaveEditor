@echo off
rem Builds MW5 Save Editor, installs it to <Release folder>\Mods.MechWarrior5.SaveEditor and makes its desktop icon (run.ps1).
set "APPS="
for /f "usebackq delims=" %%p in (`powershell -NoProfile -ExecutionPolicy Bypass -Command ". '%~dp0..\mindattic-agent-standard\shared\paths.ps1'; Get-MindAtticRelease"`) do set "APPS=%%p"
set "APP_EXE=%APPS%\Mods.MechWarrior5.SaveEditor\MW5SaveEditor.exe"
echo.
echo   MW5 Save Editor
echo     1^) Deploy ^& Run
echo     2^) Run
echo.
choice /c 12 /n /m "  Choose 1 or 2: "
if errorlevel 2 goto run
:deploy
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0run.ps1" -Republish -Launch %*
if errorlevel 1 (
    echo Deploy failed.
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
    goto deploy
)
start "" "%APP_EXE%"
exit /b 0
