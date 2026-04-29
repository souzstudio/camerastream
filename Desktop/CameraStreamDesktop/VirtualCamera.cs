using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace CameraStreamDesktop
{
    public class VirtualCamera
    {
        private IntPtr deviceHandle = IntPtr.Zero;
        public bool IsRunning { get; private set; }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr CreateFile(
            string lpFileName,
            uint dwDesiredAccess,
            uint dwShareMode,
            IntPtr lpSecurityAttributes,
            uint dwCreationDisposition,
            uint dwFlagsAndAttributes,
            IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool DeviceIoControl(
            IntPtr hDevice,
            uint dwIoControlCode,
            IntPtr lpInBuffer,
            uint nInBufferSize,
            IntPtr lpOutBuffer,
            uint nOutBufferSize,
            out uint lpBytesReturned,
            IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        private const uint GENERIC_WRITE = 0x40000000;
        private const uint FILE_SHARE_WRITE = 0x00000002;
        private const uint OPEN_EXISTING = 3;
        private const string VCAM_DEVICE = "\\\\.\\CameraStreamVCam";

        public void Start()
        {
            try
            {
                // Try to open virtual camera device
                deviceHandle = CreateFile(
                    VCAM_DEVICE,
                    GENERIC_WRITE,
                    FILE_SHARE_WRITE,
                    IntPtr.Zero,
                    OPEN_EXISTING,
                    0,
                    IntPtr.Zero);

                if (deviceHandle == IntPtr.Zero || deviceHandle.ToInt32() == -1)
                {
                    // Virtual camera driver not installed
                    System.Windows.Forms.MessageBox.Show(
                        "Virtual Camera driver not found.\n\n" +
                        "Install OBS Virtual Camera or use the included driver installer.",
                        "Virtual Camera",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Information);
                    return;
                }

                IsRunning = true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Failed to start virtual camera: {ex.Message}",
                    "Error",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        public void Stop()
        {
            if (deviceHandle != IntPtr.Zero)
            {
                CloseHandle(deviceHandle);
                deviceHandle = IntPtr.Zero;
            }
            IsRunning = false;
        }

        public void SendFrame(Image frame)
        {
            if (!IsRunning || deviceHandle == IntPtr.Zero) return;

            try
            {
                using (var bitmap = new Bitmap(frame))
                {
                    var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
                    var bmpData = bitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

                    try
                    {
                        uint bytesReturned;
                        DeviceIoControl(
                            deviceHandle,
                            0x222000, // IOCTL_SEND_FRAME
                            bmpData.Scan0,
                            (uint)(bmpData.Stride * bitmap.Height),
                            IntPtr.Zero,
                            0,
                            out bytesReturned,
                            IntPtr.Zero);
                    }
                    finally
                    {
                        bitmap.UnlockBits(bmpData);
                    }
                }
            }
            catch
            {
                // Ignore frame send errors
            }
        }
    }
}
