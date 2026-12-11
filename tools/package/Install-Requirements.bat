@echo off
rem MW5 Save Editor: checks for what MW5SaveEditor.exe needs and installs anything missing (M5SE-T284).
rem
rem The editor needs one thing: Microsoft's .NET 10 Desktop Runtime (x64). If it is missing, this installs it with
rem winget, Microsoft's own package manager built into Windows 10 and 11 (package Microsoft.DotNet.DesktopRuntime.10).
rem Nothing else is downloaded, and the editor itself never goes online. Windows may ask for permission to install.
setlocal
title MW5 Save Editor - requirements
set "PACKAGE=Microsoft.DotNet.DesktopRuntime.10"
set "DOTNET_ROOT64=%ProgramW6432%"
if not defined DOTNET_ROOT64 set "DOTNET_ROOT64=%ProgramFiles%"
set "RUNTIMES=%DOTNET_ROOT64%\dotnet\shared\Microsoft.WindowsDesktop.App"

echo MW5 Save Editor needs the .NET 10 Desktop Runtime (x64).
echo.
call :check
if not errorlevel 1 goto :ready

echo It is not installed.
rem winget lives in the user's WindowsApps folder, which a cmd window started some ways is missing from PATH.
set "WINGET=winget"
where winget >nul 2>nul
if errorlevel 1 set "WINGET=%LOCALAPPDATA%\Microsoft\WindowsApps\winget.exe"
if not "%WINGET%"=="winget" if not exist "%WINGET%" goto :nowinget

echo Installing it with winget from Microsoft. Windows may ask for permission.
echo.
"%WINGET%" install --id %PACKAGE% --exact --architecture x64 --silent --accept-package-agreements --accept-source-agreements
echo.
call :check
if not errorlevel 1 goto :ready
echo The install did not finish. Run this file again, or install the ".NET Desktop Runtime 10" (x64) by hand from
echo https://dotnet.microsoft.com/download/dotnet/10.0
goto :end

:nowinget
echo winget is not available on this PC (it comes with the App Installer from the Microsoft Store).
echo Install the ".NET Desktop Runtime 10" (x64) by hand from https://dotnet.microsoft.com/download/dotnet/10.0
echo then run MW5SaveEditor.exe.
goto :end

:ready
echo Found: everything MW5 Save Editor needs is installed.
echo.
choice /c YN /m "Start MW5 Save Editor now"
if errorlevel 2 exit /b 0
start "" "%~dp0MW5SaveEditor.exe"
endlocal
exit /b 0

:end
echo.
pause
endlocal
exit /b 1

rem Sets errorlevel 0 when a .NET 10 Desktop Runtime is installed, 1 when not.
:check
dir /b /ad "%RUNTIMES%\10.*" >nul 2>nul
exit /b
