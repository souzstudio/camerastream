@echo off
echo Installing CameraStream Virtual Camera Driver...
echo.

net session >nul 2>&1
if %errorLevel% neq 0 (
    echo This script requires administrator privileges.
    echo Please run as Administrator.
    pause
    exit /b 1
)

echo Registering virtual camera filter...
regsvr32 /s CameraStreamVCam.dll

if %errorLevel% equ 0 (
    echo.
    echo Virtual Camera Driver installed successfully!
    echo You can now use CameraStream as a camera source in OBS, Zoom, etc.
) else (
    echo.
    echo Installation failed. Please check if the DLL file exists.
)

echo.
pause
