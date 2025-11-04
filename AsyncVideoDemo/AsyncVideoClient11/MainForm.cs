using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AsyncVideoClient11
{
    public partial class MainForm : Form
    {
        private const string ServerIP = "127.0.0.1";
        private const int ServerPort = 9000;

        // Giả định tổng dung lượng file (tương đương 17931 KB đã thấy trên Server Console)
        // Đây là cách tính tiến trình khi Server không gửi trước tổng dung lượng.
        private const long EstimatedTotalBytes = 17931 * 1024;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "Ứng dụng sẵn sàng. Nhấn Download để bắt đầu tải video.";
            btnDownload.Enabled = true;
        }

        private async void btnDownload_Click(object sender, EventArgs e) // Hàm Tải Chính
        {
            btnDownload.Enabled = false; // Vô hiệu hóa nút trong khi tải

            try
            {
                lblStatus.Text = "Đang kết nối đến server...";
                using (TcpClient client = new TcpClient())
                {
                    // 1. Kết nối
                    await client.ConnectAsync(ServerIP, ServerPort);
                    lblStatus.Text = "Đã kết nối. Đang tải video...";

                    using (NetworkStream ns = client.GetStream())
                    {
                        // 2. Mở FileStream để ghi
                        string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "received_video_11.mp4");
                        using (FileStream fs = new FileStream(savePath, FileMode.Create, FileAccess.Write))
                        {
                            byte[] buffer = new byte[4096];
                            int bytesRead;
                            long totalBytesReceived = 0;

                            progressBar1.Value = 0;

                            // 3. Đọc và Ghi dữ liệu
                            while ((bytesRead = await ns.ReadAsync(buffer, 0, buffer.Length)) > 0)
                            {
                                await fs.WriteAsync(buffer, 0, bytesRead);
                                totalBytesReceived += bytesRead;

                                // 4. Cập nhật Tiến trình (Sử dụng Invoke để cập nhật UI từ luồng nền)
                                if (EstimatedTotalBytes > 0)
                                {
                                    int progress = (int)((totalBytesReceived * 100) / EstimatedTotalBytes);
                                    if (progress > 100) progress = 100;

                                    this.Invoke((MethodInvoker)delegate
                                    {
                                        progressBar1.Value = progress;
                                        lblStatus.Text = $"Đang tải... {progress}% ({totalBytesReceived / 1024} KB)";
                                    });
                                }
                                else
                                {
                                    this.Invoke((MethodInvoker)delegate
                                    {
                                        lblStatus.Text = $"Đang tải... ({totalBytesReceived / 1024} KB)";
                                    });
                                }
                            }

                            // 5. Kết thúc
                            this.Invoke((MethodInvoker)delegate
                            {
                                lblStatus.Text = $"Tải xong! Video lưu tại {savePath}";
                                progressBar1.Value = 100;
                            });
                        } // Kết thúc FileStream
                    } // Kết thúc NetworkStream
                } // Kết thúc TcpClient
            }
            catch (Exception ex)
            {
                // Xử lý lỗi
                this.Invoke((MethodInvoker)delegate
                {
                    lblStatus.Text = "❌ Lỗi: " + ex.Message;
                    progressBar1.Value = 0;
                });
            }
            finally
            {
                // Luôn bật lại nút sau khi tải xong/gặp lỗi
                this.Invoke((MethodInvoker)delegate
                {
                    btnDownload.Enabled = true;
                });
            }
        }

        // Thêm hàm rỗng này để tránh lỗi biên dịch do MainForm.Designer.cs gọi nó
        private void btnDownload_Click_1(object sender, EventArgs e)
        {
            // Nếu bạn không sửa trong MainForm.Designer.cs, client sẽ gọi hàm rỗng này và không tải gì cả.
            // Để client hoạt động, bạn phải sửa dòng:
            // this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click_1);
            // thành:
            // this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);

            // Tạm thời gọi hàm chính để sửa nhanh lỗi này
            btnDownload_Click(sender, e);
        }
    }
}
