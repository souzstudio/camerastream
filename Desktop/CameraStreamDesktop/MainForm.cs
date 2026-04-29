using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using System.Diagnostics;

namespace CameraStreamDesktop
{
    public partial class MainForm : Form
    {
        private TcpListener server;
        private TcpClient client;
        private Thread listenerThread;
        private VirtualCamera virtualCamera;
        private Image currentFrame;
        private Process iproxyProcess;
        private int targetFPS = 30;
        private float quality = 0.8f;
        private bool mirrorImage = false;
        private bool autoRotate = true;

        public MainForm()
        {
            InitializeComponent();
            virtualCamera = new VirtualCamera();
            StartServer();
        }

        private void InitializeComponent()
        {
            this.Text = "CameraStream Desktop";
            this.Size = new Size(1200, 800);
            this.BackColor = Color.Black;
            this.StartPosition = FormStartPosition.CenterScreen;

            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(20, 20, 20)
            };

            var titleLabel = new Label
            {
                Text = "CameraStream Desktop",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                AutoSize = true
            };

            var statusLabel = new Label
            {
                Name = "statusLabel",
                Text = "● Waiting for connection...",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(this.Width - 250, 20),
                AutoSize = true
            };

            var usbStatusLabel = new Label
            {
                Name = "usbStatusLabel",
                Text = "USB: Not connected",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(20, 50),
                AutoSize = true
            };

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(statusLabel);
            headerPanel.Controls.Add(usbStatusLabel);

            var videoPanel = new PictureBox
            {
                Name = "videoPanel",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            var vcamButton = new Button
            {
                Text = "Start Virtual Camera",
                Name = "vcamButton",
                Size = new Size(200, 40),
                Location = new Point(20, this.Height - 80),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            vcamButton.Click += VcamButton_Click;

            var usbButton = new Button
            {
                Text = "Enable USB Mode",
                Name = "usbButton",
                Size = new Size(200, 40),
                Location = new Point(240, this.Height - 80),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            usbButton.Click += UsbButton_Click;

            // Settings Panel
            var settingsPanel = new Panel
            {
                Name = "settingsPanel",
                Size = new Size(250, 300),
                Location = new Point(this.Width - 270, 100),
                BackColor = Color.FromArgb(30, 30, 30),
                BorderStyle = BorderStyle.FixedSingle
            };

            var settingsTitle = new Label
            {
                Text = "Settings",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 10),
                AutoSize = true
            };

            var fpsLabel = new Label
            {
                Text = "FPS:",
                ForeColor = Color.White,
                Location = new Point(10, 50),
                AutoSize = true
            };

            var fpsCombo = new ComboBox
            {
                Name = "fpsCombo",
                Location = new Point(10, 70),
                Width = 230,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            fpsCombo.Items.AddRange(new object[] { "15 FPS", "30 FPS", "60 FPS" });
            fpsCombo.SelectedIndex = 1;
            fpsCombo.SelectedIndexChanged += (s, e) =>
            {
                targetFPS = fpsCombo.SelectedIndex == 0 ? 15 : fpsCombo.SelectedIndex == 1 ? 30 : 60;
            };

            var qualityLabel = new Label
            {
                Text = "Quality:",
                ForeColor = Color.White,
                Location = new Point(10, 110),
                AutoSize = true
            };

            var qualityCombo = new ComboBox
            {
                Name = "qualityCombo",
                Location = new Point(10, 130),
                Width = 230,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            qualityCombo.Items.AddRange(new object[] { "Low (0.5)", "Medium (0.7)", "High (0.8)", "Ultra (0.95)" });
            qualityCombo.SelectedIndex = 2;
            qualityCombo.SelectedIndexChanged += (s, e) =>
            {
                quality = qualityCombo.SelectedIndex == 0 ? 0.5f : 
                          qualityCombo.SelectedIndex == 1 ? 0.7f : 
                          qualityCombo.SelectedIndex == 2 ? 0.8f : 0.95f;
            };

            var mirrorCheck = new CheckBox
            {
                Name = "mirrorCheck",
                Text = "Mirror Image",
                ForeColor = Color.White,
                Location = new Point(10, 170),
                AutoSize = true
            };
            mirrorCheck.CheckedChanged += (s, e) => { mirrorImage = mirrorCheck.Checked; };

            var rotateCheck = new CheckBox
            {
                Name = "rotateCheck",
                Text = "Auto Rotate",
                ForeColor = Color.White,
                Location = new Point(10, 200),
                AutoSize = true,
                Checked = true
            };
            rotateCheck.CheckedChanged += (s, e) => { autoRotate = rotateCheck.Checked; };

            settingsPanel.Controls.Add(settingsTitle);
            settingsPanel.Controls.Add(fpsLabel);
            settingsPanel.Controls.Add(fpsCombo);
            settingsPanel.Controls.Add(qualityLabel);
            settingsPanel.Controls.Add(qualityCombo);
            settingsPanel.Controls.Add(mirrorCheck);
            settingsPanel.Controls.Add(rotateCheck);

            this.Controls.Add(videoPanel);
            this.Controls.Add(headerPanel);
            this.Controls.Add(settingsPanel);
            this.Controls.Add(vcamButton);
            this.Controls.Add(usbButton);
            
            settingsPanel.BringToFront();

            this.Resize += (s, e) =>
            {
                statusLabel.Location = new Point(this.Width - 250, 20);
                vcamButton.Location = new Point(20, this.Height - 80);
                usbButton.Location = new Point(240, this.Height - 80);
                var sp = this.Controls.Find("settingsPanel", true);
                if (sp.Length > 0)
                    sp[0].Location = new Point(this.Width - 270, 100);
            };
        }

        private void StartServer()
        {
            listenerThread = new Thread(() =>
            {
                server = new TcpListener(IPAddress.Any, 8888);
                server.Start();

                while (true)
                {
                    try
                    {
                        client = server.AcceptTcpClient();
                        client.NoDelay = true;
                        client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
                        UpdateStatus("● Connected", Color.LimeGreen);

                        var stream = client.GetStream();
                        byte[] sizeBuffer = new byte[4];

                        while (client.Connected)
                        {
                            // Read frame size
                            int bytesRead = stream.Read(sizeBuffer, 0, 4);
                            if (bytesRead == 0) break;

                            int frameSize = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(sizeBuffer, 0));
                            
                            // Skip keepalive packets
                            if (frameSize == 255 || frameSize == -1) continue;

                            // Read frame data
                            byte[] frameBuffer = new byte[frameSize];
                            int totalRead = 0;
                            while (totalRead < frameSize)
                            {
                                bytesRead = stream.Read(frameBuffer, totalRead, frameSize - totalRead);
                                if (bytesRead == 0) break;
                                totalRead += bytesRead;
                            }

                            if (totalRead == frameSize)
                            {
                                using (var ms = new System.IO.MemoryStream(frameBuffer))
                                {
                                    var frame = Image.FromStream(ms);
                                    UpdateFrame(frame);
                                    virtualCamera.SendFrame(frame);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                    finally
                    {
                        UpdateStatus("● Disconnected", Color.Gray);
                    }
                }
            });
            listenerThread.IsBackground = true;
            listenerThread.Start();
        }

        private void UpdateStatus(string text, Color color)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateStatus(text, color)));
                return;
            }

            var statusLabel = this.Controls.Find("statusLabel", true)[0] as Label;
            if (statusLabel != null)
            {
                statusLabel.Text = text;
                statusLabel.ForeColor = color;
            }
        }

        private void UpdateFrame(Image frame)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateFrame(frame)));
                return;
            }

            var videoPanel = this.Controls.Find("videoPanel", true)[0] as PictureBox;
            if (videoPanel != null)
            {
                currentFrame?.Dispose();
                
                // Apply transformations
                var processedFrame = (Image)frame.Clone();
                
                if (mirrorImage)
                {
                    processedFrame.RotateFlip(RotateFlipType.RotateNoneFlipX);
                }
                
                if (autoRotate)
                {
                    // Auto-rotate based on image orientation
                    if (frame.Width < frame.Height)
                    {
                        // Portrait image - rotate 90 degrees for landscape display
                        processedFrame.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    }
                }
                
                currentFrame = processedFrame;
                videoPanel.Image = processedFrame;
            }
        }

        private void VcamButton_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (virtualCamera.IsRunning)
            {
                virtualCamera.Stop();
                button.Text = "Start Virtual Camera";
                button.BackColor = Color.FromArgb(0, 120, 215);
            }
            else
            {
                virtualCamera.Start();
                button.Text = "Stop Virtual Camera";
                button.BackColor = Color.FromArgb(200, 50, 50);
            }
        }

        private void UsbButton_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            
            if (iproxyProcess != null && !iproxyProcess.HasExited)
            {
                iproxyProcess.Kill();
                iproxyProcess = null;
                button.Text = "Enable USB Mode";
                button.BackColor = Color.FromArgb(50, 50, 50);
                UpdateUSBStatus("USB mode disabled", Color.Gray);
                return;
            }

            try
            {
                iproxyProcess = new Process();
                iproxyProcess.StartInfo.FileName = "iproxy";
                iproxyProcess.StartInfo.Arguments = "8888 8888";
                iproxyProcess.StartInfo.UseShellExecute = false;
                iproxyProcess.StartInfo.CreateNoWindow = true;
                iproxyProcess.Start();
                
                button.Text = "Disable USB Mode";
                button.BackColor = Color.FromArgb(0, 150, 0);
                UpdateUSBStatus("USB active - use 127.0.0.1 on iPhone", Color.LimeGreen);
                
                MessageBox.Show(
                    "USB mode enabled!\n\n" +
                    "On iPhone:\n" +
                    "1. Server IP: 127.0.0.1\n" +
                    "2. Select USB\n" +
                    "3. Start Streaming",
                    "USB Active",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(
                    "iproxy not found!\n\n" +
                    "Install: choco install libimobiledevice\n" +
                    "Or use WiFi mode instead!",
                    "USB Mode",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void UpdateUSBStatus(string text, Color color)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateUSBStatus(text, color)));
                return;
            }

            var usbStatusLabel = this.Controls.Find("usbStatusLabel", true);
            if (usbStatusLabel.Length > 0 && usbStatusLabel[0] is Label label)
            {
                label.Text = text;
                label.ForeColor = color;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            virtualCamera?.Stop();
            iproxyProcess?.Kill();
            client?.Close();
            server?.Stop();
            base.OnFormClosing(e);
        }
    }
}
