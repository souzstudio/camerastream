using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace CameraStreamDesktop
{
    public partial class MainForm : Form
    {
        private TcpListener server;
        private TcpClient client;
        private Thread listenerThread;
        private VirtualCamera virtualCamera;
        private Image currentFrame;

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

            // Header Panel
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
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

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(statusLabel);

            // Video Panel
            var videoPanel = new PictureBox
            {
                Name = "videoPanel",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            // Virtual Camera Button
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

            this.Controls.Add(headerPanel);
            this.Controls.Add(videoPanel);
            this.Controls.Add(vcamButton);

            this.Resize += (s, e) =>
            {
                statusLabel.Location = new Point(this.Width - 250, 20);
                vcamButton.Location = new Point(20, this.Height - 80);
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            virtualCamera?.Stop();
            client?.Close();
            server?.Stop();
            base.OnFormClosing(e);
        }
    }
}
