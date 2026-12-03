
using System;
using System.Linq;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows.Forms;
using DeviceManagement.DTO;
using DeviceManagement.BUS;

namespace DeviceManagement.GUI
{
    public class frmAsyncReport : Form
    {
        private Button btnLoadReport;

        private DataGridView dgvReport;

        private Label lblTotalRevenue;
        private Label lblTotalSold;
        private Label lblSync;

        private readonly DeviceBUS bus = new DeviceBUS();

        private readonly CancellationTokenSource cts =
            new CancellationTokenSource();

        private Task syncTask;

        private Task<List<RevenueDTO>> reportTask;

        private frmMain busyOwner;

        public frmAsyncReport()
        {
            InitializeComponent();

            btnLoadReport.Click += BtnLoadReport_Click;

            Shown += (s, e) => StartBackgroundSync();

            FormClosed += FrmAsyncReport_FormClosed;
        }

        // ==================================
        // 1. KHỞI TẠO GIAO DIỆN
        // ==================================

        private void InitializeComponent()
        {
            Name = "frmAsyncReport";

            Text = "THỐNG KÊ DOANH THU VÀ ĐỒNG BỘ";

            Size = new Size(950, 600);

            MinimumSize = new Size(650, 400);

            Font = new Font("Segoe UI", 10);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(10)
            };

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 80));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 35));

            Controls.Add(layout);

            var title = new Label
            {
                Text = "BÁO CÁO THỐNG KÊ DOANH THU",
                Dock = DockStyle.Fill,

                Font = new Font(
                    "Segoe UI", 17, FontStyle.Bold),

                TextAlign =
                    ContentAlignment.MiddleCenter,

                BackColor = Color.FromArgb(25, 61, 102),
                ForeColor = Color.White
            };

            layout.Controls.Add(title, 0, 0);

            btnLoadReport = new Button
            {
                Name = "btnLoadReport",
                Text = "Tải báo cáo doanh thu",
                Dock = DockStyle.Fill,
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,

                Font = new Font(
                    "Segoe UI", 12, FontStyle.Bold)
            };

            layout.Controls.Add(btnLoadReport, 0, 1);

            var summary = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };

            summary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            summary.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            lblTotalSold = new Label
            {
                Text = "Số lượng đã bán: 0",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.White,
                ForeColor = Color.DarkBlue,

                Font = new Font(
                    "Segoe UI", 14, FontStyle.Bold)
            };

            lblTotalRevenue = new Label
            {
                Text = "Doanh thu: 0 ₫",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.White,
                ForeColor = Color.SeaGreen,

                Font = new Font(
                    "Segoe UI", 14, FontStyle.Bold)
            };

            summary.Controls.Add(lblTotalSold, 0, 0);
            summary.Controls.Add(lblTotalRevenue, 1, 0);

            layout.Controls.Add(summary, 0, 2);

            dgvReport = new DataGridView
            {
                Name = "dgvReport",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                MultiSelect = false,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvReport.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Ngày báo cáo",
                    DataPropertyName = "ReportDate",

                    DefaultCellStyle =
                        new DataGridViewCellStyle
                        {
                            Format = "dd/MM/yyyy"
                        }
                });

            dgvReport.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Số lượng đã bán",
                    DataPropertyName = "TotalSold"
                });

            dgvReport.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Doanh thu",
                    DataPropertyName = "Revenue",

                    DefaultCellStyle =
                        new DataGridViewCellStyle
                        {
                            Format = "#,##0.## '₫'",
                            FormatProvider = DeviceBUS.Vi
                        }
                });

            dgvReport.EnableHeadersVisualStyles = false;

            dgvReport.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(25, 61, 102);

            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvReport.RowTemplate.Height = 35;

            layout.Controls.Add(dgvReport, 0, 3);

            lblSync = new Label
            {
                Name = "lblSync",
                Text = "Đang khởi tạo đồng bộ...",
                Dock = DockStyle.Fill,
                ForeColor = Color.DarkGreen,
                TextAlign = ContentAlignment.MiddleLeft
            };

            layout.Controls.Add(lblSync, 0, 4);
        }

        // ==================================
        // 2. ASYNC/AWAIT - TẢI BÁO CÁO
        // ==================================

        private async void BtnLoadReport_Click(
            object sender, EventArgs e)
        {
            btnLoadReport.Enabled = false;
            btnLoadReport.Text = "Đang tải dữ liệu...";

            CancellationToken token = cts.Token;

            busyOwner = MdiParent as frmMain;

            if (busyOwner != null)
                busyOwner.BeginWork();

            try
            {
                // Thực hiện công việc nặng trên Thread phụ.

                reportTask = Task.Run(async () =>
                {
                    // Giả lập tác vụ mất 4 giây.

                    await Task.Delay(4000, token)
                        .ConfigureAwait(false);

                    token.ThrowIfCancellationRequested();

                    // Truy vấn dữ liệu thực tế PostgreSQL.

                    List<RevenueDTO> result = bus.GetRevenue();

                    token.ThrowIfCancellationRequested();

                    return result;

                }, token);

                // Không khóa UI Thread trong thời gian chờ.

                List<RevenueDTO> reports = await reportTask;

                if (IsDisposed || token.IsCancellationRequested)
                    return;

                // Sau await, quay trở về UI Thread.

                dgvReport.DataSource = reports;

                decimal totalRevenue =
                    reports.Sum(p => p.Revenue);

                long totalSold =
                    reports.Sum(p => p.TotalSold);

                lblTotalRevenue.Text =
                    "Doanh thu: " +
                    totalRevenue.ToString(
                        "#,##0.## '₫'", DeviceBUS.Vi);

                lblTotalSold.Text =
                    "Số lượng đã bán: " +
                    totalSold.ToString("N0", DeviceBUS.Vi);

                MessageBox.Show(
                    this,
                    "Tải báo cáo thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                // Tác vụ bị hủy khi người dùng đóng Form.
            }
            catch (Exception ex)
            {
                if (!IsDisposed &&
                    !token.IsCancellationRequested)
                {
                    MessageBox.Show(
                        "Lỗi tải báo cáo!\n" + ex.Message);
                }
            }
            finally
            {
                ReleaseBusy();

                if (!IsDisposed &&
                    !token.IsCancellationRequested)
                {
                    btnLoadReport.Enabled = true;

                    btnLoadReport.Text =
                        "Tải báo cáo doanh thu";
                }
            }
        }

        // ==================================
        // 3. BACKGROUND TASK - ĐỒNG BỘ 2 GIÂY
        // ==================================

        private void StartBackgroundSync()
        {
            if (syncTask != null)
                return;

            CancellationToken token = cts.Token;

            syncTask = Task.Run(async () =>
            {
                Random random = new Random();

                int totalOrders = 0;

                try
                {
                    while (!token.IsCancellationRequested)
                    {
                        await Task.Delay(2000, token)
                            .ConfigureAwait(false);

                        // Giả lập có đơn hàng mới.

                        int newOrders = random.Next(0, 6);

                        totalOrders += newOrders;

                        string message =
                            "[ĐỒNG BỘ GIẢ LẬP] " +
                            DateTime.Now.ToString("HH:mm:ss") +
                            " | Đơn mới: " + newOrders +
                            " | Tổng: " + totalOrders;

                        token.ThrowIfCancellationRequested();

                        UpdateSyncSafe(message, token);
                    }
                }
                catch (OperationCanceledException)
                {
                    // Kết thúc khi đóng Form.
                }
                catch (InvalidOperationException)
                {
                    // Handle của Form có thể đã bị hủy
                    // trong lúc tiến trình đang kết thúc.
                    if (!token.IsCancellationRequested)
                        throw;
                }

            }, token);
        }

        // ==================================
        // 4. SAFE CROSS-THREAD - INVOKE
        // ==================================

        private void UpdateSyncSafe(
            string message, CancellationToken token)
        {
            if (token.IsCancellationRequested)
                return;

            if (InvokeRequired)
            {
                // Chuyển công việc sang UI Thread.

                this.Invoke(new Action(() =>
                {
                    if (!token.IsCancellationRequested &&
                        !IsDisposed)
                    {
                        lblSync.Text = message;
                    }
                }));
            }
            else
            {
                // Đã ở UI Thread.

                if (!token.IsCancellationRequested &&
                    !IsDisposed)
                {
                    lblSync.Text = message;
                }
            }
        }

        // ==================================
        // 5. TẮT PROGRESS BAR
        // ==================================

        private void ReleaseBusy()
        {
            frmMain owner = busyOwner;

            busyOwner = null;

            if (owner != null && !owner.IsDisposed)
                owner.EndWork();
        }

        // ==================================
        // 6. DỪNG TASK KHI ĐÓNG FORM
        // ==================================

        private void FrmAsyncReport_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            cts.Cancel();

            ReleaseBusy();

            Task background =
                syncTask ?? Task.CompletedTask;

            Task report =
                (Task)reportTask ?? Task.CompletedTask;

            // Không dùng Wait() trên UI Thread.

            Task.WhenAll(background, report)
                .ContinueWith(t =>
                {
                    // Quan sát exception nếu tác vụ có lỗi.
                    var error = t.Exception;

                    cts.Dispose();

                }, TaskScheduler.Default);
        }
    }
}
