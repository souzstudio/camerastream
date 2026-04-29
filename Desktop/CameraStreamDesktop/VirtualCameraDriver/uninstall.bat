@echo off
echo Uninstalling CameraStream Virtual Camera Driver...
echo.

net session >nul 2>&1
if %errorLevel% neq 0 (
    echo This script requires administrator privileges.
    echo Please run as Administrator.
    pause
    exit /b 1
)

echo Unregistering virtual camera filter...
regsvr32 /u /s CameraStreamVCam.dll

if %errorLevel% equ 0 (
    echo.
    echo Virtual Camera Driver uninstalled successfully!
) else (
    echo.
    echo Uninstallation failed.
)

echo.
pause
