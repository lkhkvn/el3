using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AsyncVideoClient2
{
    public partial class MainForm1 : Form
    {
        public MainForm1()
        {
            InitializeComponent();
        }

        private async void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                btnDownload.Enabled = false;
                lblStatus.Text = "Đang tải video...";
                progressBar1.Value = 0;

                using (TcpClient client = new TcpClient())
                {
                    await client.ConnectAsync("127.0.0.1", 9000);
                    using (NetworkStream ns = client.GetStream())
                    using (FileStream fs = new FileStream("received_client2.mp4", FileMode.Create, FileAccess.Write))
                    {
                        byte[] buffer = new byte[4096];
                        int bytesRead;
                        long totalBytes = 0;

                        while ((bytesRead = await ns.ReadAsync(buffer, 0, buffer.Length)) > 0)
                        {
                            await fs.WriteAsync(buffer, 0, bytesRead);
                            totalBytes += bytesRead;

                            // Cập nhật tiến trình
                            int percent = (int)Math.Min(100, totalBytes / 100000);
                            progressBar1.Value = percent;
                        }
                    }
                }

                lblStatus.Text = " Tải xong video!";
            }
            catch (Exception ex)
            {
                lblStatus.Text = " Lỗi: " + ex.Message;
            }
            finally
            {
                btnDownload.Enabled = true;
            }
        }

        private void MainForm1_Load(object sender, EventArgs e)
        {

        }
    }
}
