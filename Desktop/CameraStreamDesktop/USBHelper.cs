using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CameraStreamDesktop
{
    public class USBHelper
    {
        private static readonly string iproxyPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CameraStream", "iproxy.exe");

        public static async Task<bool> EnsureIproxyInstalled()
        {
            if (File.Exists(iproxyPath))
                return true;

            var result = MessageBox.Show(
                "USB mode requires iproxy tool.\n\nDownload automatically?",
                "USB Mode",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(iproxyPath));
                    
                    // Download iproxy (simplified - in production use proper installer)
                    MessageBox.Show(
                        "Please download libimobiledevice from:\n" +
                        "https://github.com/libimobiledevice-win32/imobiledevice-net/releases\n\n" +
                        "Extract and place iproxy.exe in:\n" + 
                        Path.GetDirectoryName(iproxyPath),
                        "Manual Installation Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to setup iproxy: {ex.Message}", "Error");
                    return false;
                }
            }

            return false;
        }

        public static Process StartIproxy()
        {
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "iproxy",
                        Arguments = "8888 8888",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    }
                };

                process.Start();
                return process;
            }
            catch
            {
                // iproxy not in PATH, try manual install
                MessageBox.Show(
                    "USB mode requires iproxy.\n\n" +
                    "Install via Chocolatey:\n" +
                    "choco install libimobiledevice\n\n" +
                    "Or download from:\n" +
                    "https://github.com/libimobiledevice-win32/imobiledevice-net/releases",
                    "iproxy Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }
        }

        public static bool CheckiPhoneConnected()
        {
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "idevice_id",
                        Arguments = "-l",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true
                    }
                };

                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                return !string.IsNullOrWhiteSpace(output);
            }
            catch
            {
                return false;
            }
        }
    }
}
