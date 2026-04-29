@echo off
echo Starting USB tunnel for iPhone...
echo.
echo Make sure:
echo 1. iPhone is connected via USB
echo 2. iTunes is installed
echo 3. iPhone is trusted on this PC
echo.

python -m pip install pymobiledevice3 2>nul

python -c "from pymobiledevice3.usbmux import select_device; from pymobiledevice3.lockdown import create_using_usbmux; device = select_device(); lockdown = create_using_usbmux(device.serial); print('Device:', lockdown.display_name); lockdown.start_tunnel(8888, 8888)"

pause
