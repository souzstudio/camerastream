using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StreamHelperDesktop
{
    public class MainForm : Form
    {
        private Button startButton = null!;
        private Button stopButton = null!;
        private Label statusLabel = null!;
        private Label ipLabel = null!;
        private TextBox portTextBox = null!;
        private PictureBox previewBox = null!;
        
        private TcpListener? server;
        private CancellationTokenSource? cts;
        private bool isRunning = false;

        public MainForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            Text = "StreamHelper Desktop";
            Size = new Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;

            var titleLabel = new Label
            {
                Text = "StreamHelper - Виртуальная камера",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            ipLabel = new Label
            {
                Text = $"IP адрес: {GetLocalIPAddress()}",
                Location = new Point(20, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            var portLabel = new Label
            {
                Text = "Порт:",
                Location = new Point(20, 90),
                AutoSize = true
            };

            portTextBox = new TextBox
            {
                Text = "9001",
                Location = new Point(70, 87),
                Width = 100
            };

            startButton = new Button
            {
                Text = "Запустить сервер",
                Location = new Point(20, 120),
                Size = new Size(150, 35),
                BackColor = Color.Green,
                ForeColor = Color.White
            };
            startButton.Click += StartButton_Click;

            stopButton = new Button
            {
                Text = "Остановить",
                Location = new Point(180, 120),
                Size = new Size(150, 35),
                BackColor = Color.Red,
                ForeColor = Color.White,
                Enabled = false
            };
            stopButton.Click += StopButton_Click;

            statusLabel = new Label
            {
                Text = "Статус: Остановлен",
                Location = new Point(20, 165),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            previewBox = new PictureBox
            {
                Location = new Point(20, 200),
                Size = new Size(750, 350),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Black
            };

            Controls.AddRange(new Control[] { 
                titleLabel, ipLabel, portLabel, portTextBox, 
                startButton, stopButton, statusLabel, previewBox 
            });
        }

        private string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return "Не найден";
        }

        private async void StartButton_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(portTextBox.Text, out int port))
            {
                MessageBox.Show("Неверный порт", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                server = new TcpListener(IPAddress.Any, port);
                server.Start();
                
                isRunning = true;
                cts = new CancellationTokenSource();
                
                startButton.Enabled = false;
                stopButton.Enabled = true;
                portTextBox.Enabled = false;
                
                statusLabel.Text = $"Статус: Ожидание подключения на порту {port}";
                statusLabel.ForeColor = Color.Green;

                await Task.Run(() => AcceptClients(cts.Token));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopButton_Click(object? sender, EventArgs e)
        {
            StopServer();
        }

        private void StopServer()
        {
            isRunning = false;
            cts?.Cancel();
            server?.Stop();
            
            startButton.Enabled = true;
            stopButton.Enabled = false;
            portTextBox.Enabled = true;
            
            statusLabel.Text = "Статус: Остановлен";
            statusLabel.ForeColor = Color.Black;
            
            if (previewBox.Image != null)
            {
                previewBox.Image.Dispose();
                previewBox.Image = null;
            }
        }

        private async Task AcceptClients(CancellationToken token)
        {
            while (isRunning && !token.IsCancellationRequested)
            {
                try
                {
                    var client = await server!.AcceptTcpClientAsync(token);
                    _ = Task.Run(() => HandleClient(client, token), token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch { }
            }
        }

        private async Task HandleClient(TcpClient client, CancellationToken token)
        {
            Invoke(() => {
                statusLabel.Text = $"Статус: Подключено - {client.Client.RemoteEndPoint}";
            });

            using var stream = client.GetStream();
            var buffer = new byte[4096];

            try
            {
                while (isRunning && !token.IsCancellationRequested && client.Connected)
                {
                    var headerBuffer = new byte[12];
                    int bytesRead = await stream.ReadAsync(headerBuffer, 0, 12, token);
                    
                    if (bytesRead < 12) break;

                    int width = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(headerBuffer, 0));
                    int height = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(headerBuffer, 4));
                    int stride = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(headerBuffer, 8));

                    int dataSize = stride * height;
                    var frameData = new byte[dataSize];
                    
                    int totalRead = 0;
                    while (totalRead < dataSize && !token.IsCancellationRequested)
                    {
                        bytesRead = await stream.ReadAsync(frameData, totalRead, dataSize - totalRead, token);
                        if (bytesRead == 0) break;
                        totalRead += bytesRead;
                    }

                    if (totalRead == dataSize)
                    {
                        UpdatePreview(frameData, width, height, stride);
                    }
                }
            }
            catch (Exception ex)
            {
                Invoke(() => {
                    statusLabel.Text = $"Статус: Ошибка - {ex.Message}";
                    statusLabel.ForeColor = Color.Red;
                });
            }
            finally
            {
                client.Close();
                Invoke(() => {
                    if (isRunning)
                    {
                        statusLabel.Text = "Статус: Ожидание подключения";
                    }
                });
            }
        }

        private void UpdatePreview(byte[] data, int width, int height, int stride)
        {
            try
            {
                var bitmap = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                var bmpData = bitmap.LockBits(
                    new Rectangle(0, 0, width, height),
                    System.Drawing.Imaging.ImageLockMode.WriteOnly,
                    bitmap.PixelFormat
                );

                System.Runtime.InteropServices.Marshal.Copy(data, 0, bmpData.Scan0, data.Length);
                bitmap.UnlockBits(bmpData);

                Invoke(() => {
                    var oldImage = previewBox.Image;
                    previewBox.Image = bitmap;
                    oldImage?.Dispose();
                });
            }
            catch { }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopServer();
            base.OnFormClosing(e);
        }
    }
}
