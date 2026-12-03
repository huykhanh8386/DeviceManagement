
using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace DeviceManagement.GUI
{
    public class frmMain : Form
    {
        private MenuStrip menuStrip;
        private StatusStrip statusStrip;

        private ToolStripStatusLabel lblUser;
        private ToolStripStatusLabel lblStatus;

        private ToolStripProgressBar progressBar;

        private readonly string currentUser;

        private int activeTasks;

        public bool LogoutRequested { get; private set; }

        // ==================================
        // CONSTRUCTOR
        // ==================================

        public frmMain(string username)
        {
            currentUser = username;

            InitializeComponent();

            FormClosing += FrmMain_FormClosing;
        }

        // ==================================
        // 1. KHỞI TẠO MDI FORM
        // ==================================

        private void InitializeComponent()
        {
            Name = "frmMain";

            Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ";

            IsMdiContainer = true;

            WindowState = FormWindowState.Maximized;

            StartPosition = FormStartPosition.CenterScreen;

            Font = new Font("Segoe UI", 10);

            MinimumSize = new Size(1000, 650);

            CreateMenu();

            CreateStatusStrip();

            foreach (Control control in Controls)
            {
                if (control is MdiClient)
                {
                    control.BackColor =
                        Color.FromArgb(205, 215, 225);
                }
            }
        }

        // ==================================
        // 2. MENU STRIP
        // ==================================

        private void CreateMenu()
        {
            menuStrip = new MenuStrip
            {
                Name = "menuStrip",
                Dock = DockStyle.Top
            };

            // =========================
            // MENU HỆ THỐNG
            // =========================

            var systemMenu =
                new ToolStripMenuItem("Hệ thống");

            var logoutItem =
                new ToolStripMenuItem("Đăng xuất");

            logoutItem.Click += (s, e) =>
            {
                LogoutRequested = true;

                Close();
            };

            var exitItem =
                new ToolStripMenuItem("Thoát");

            exitItem.Click += (s, e) => Close();

            systemMenu.DropDownItems.Add(logoutItem);

            systemMenu.DropDownItems.Add(
                new ToolStripSeparator());

            systemMenu.DropDownItems.Add(exitItem);

            // =========================
            // MENU DANH MỤC
            // =========================

            var categoryMenu =
                new ToolStripMenuItem("Danh mục");

            var productItem =
                new ToolStripMenuItem("Quản lý Sản phẩm");

            productItem.Click += (s, e) =>
            {
                OpenChild<frmProductCatalog>(() =>
                {
                    var form = new frmProductCatalog();

                    form.InventoryChanged +=
                        (sender, args) =>
                            RefreshOtherForms(form);

                    return form;
                });
            };

            var stockItem =
                new ToolStripMenuItem("Quản lý Nhập xuất");

            stockItem.Click += (s, e) =>
            {
                OpenChild<frmStockMovement>(() =>
                {
                    var form = new frmStockMovement();

                    form.InventoryChanged +=
                        (sender, args) =>
                            RefreshOtherForms(form);

                    return form;
                });
            };

            categoryMenu.DropDownItems.Add(productItem);

            categoryMenu.DropDownItems.Add(stockItem);

            // =========================
            // MENU BÁO CÁO
            // =========================

            var reportMenu =
                new ToolStripMenuItem("Báo cáo");

            var revenueItem =
                new ToolStripMenuItem("Thống kê Doanh thu");

            revenueItem.Click += (s, e) =>
            {
                OpenChild<frmAsyncReport>(
                    () => new frmAsyncReport());
            };

            reportMenu.DropDownItems.Add(revenueItem);

            // =========================
            // MENU CỬA SỔ
            // =========================

            var windowMenu =
                new ToolStripMenuItem("Cửa sổ");

            var cascadeItem =
                new ToolStripMenuItem("Cascade");

            cascadeItem.Click += (s, e) =>
                LayoutMdi(MdiLayout.Cascade);

            var horizontalItem =
                new ToolStripMenuItem("Tile Horizontal");

            horizontalItem.Click += (s, e) =>
                LayoutMdi(MdiLayout.TileHorizontal);

            var verticalItem =
                new ToolStripMenuItem("Tile Vertical");

            verticalItem.Click += (s, e) =>
                LayoutMdi(MdiLayout.TileVertical);

            windowMenu.DropDownItems.Add(cascadeItem);

            windowMenu.DropDownItems.Add(horizontalItem);

            windowMenu.DropDownItems.Add(verticalItem);

            menuStrip.Items.Add(systemMenu);

            menuStrip.Items.Add(categoryMenu);

            menuStrip.Items.Add(reportMenu);

            menuStrip.Items.Add(windowMenu);

            menuStrip.MdiWindowListItem = windowMenu;

            MainMenuStrip = menuStrip;

            Controls.Add(menuStrip);
        }

        // ==================================
        // 3. STATUS STRIP VÀ PROGRESS BAR
        // ==================================

        private void CreateStatusStrip()
        {
            statusStrip = new StatusStrip
            {
                Name = "statusStrip",
                Dock = DockStyle.Bottom
            };

            lblUser = new ToolStripStatusLabel
            {
                Text = "Người dùng: " + currentUser,
                ForeColor = Color.DarkBlue
            };

            lblStatus = new ToolStripStatusLabel
            {
                Text = "Sẵn sàng",
                Spring = true,

                TextAlign =
                    ContentAlignment.MiddleRight
            };

            progressBar = new ToolStripProgressBar
            {
                Name = "progressBar",
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                AutoSize = false,
                Width = 200,
                Visible = false,

                Style =
                    ProgressBarStyle.Marquee,

                MarqueeAnimationSpeed = 30
            };

            statusStrip.Items.Add(lblUser);

            statusStrip.Items.Add(lblStatus);

            statusStrip.Items.Add(progressBar);

            Controls.Add(statusStrip);
        }

        // ==================================
        // 4. KIỂM TRA FORM CON ĐÃ MỞ
        // ==================================

        private void OpenChild<T>(Func<T> factory)
            where T : Form
        {
            T existingForm = MdiChildren
                .OfType<T>()
                .FirstOrDefault();

            if (existingForm != null)
            {
                if (existingForm.WindowState ==
                    FormWindowState.Minimized)
                {
                    existingForm.WindowState =
                        FormWindowState.Normal;
                }

                existingForm.Activate();

                return;
            }

            T childForm = factory();

            childForm.MdiParent = this;

            childForm.Show();
        }

        // ==================================
        // 5. ĐỒNG BỘ CÁC FORM QUẢN LÝ
        // ==================================

        private void RefreshOtherForms(Form source)
        {
            foreach (Form form in MdiChildren)
            {
                if (ReferenceEquals(form, source))
                    continue;

                if (form is frmProductCatalog)
                {
                    ((frmProductCatalog)form).ReloadData();
                }
                else if (form is frmStockMovement)
                {
                    ((frmStockMovement)form).ReloadData();
                }
            }
        }

        // ==================================
        // 6. BẮT ĐẦU TÁC VỤ NẶNG
        // ==================================

        public void BeginWork()
        {
            activeTasks++;

            lblStatus.Text = "Đang xử lý dữ liệu...";

            progressBar.Visible = true;

            progressBar.Style =
                ProgressBarStyle.Marquee;
        }

        // ==================================
        // 7. KẾT THÚC TÁC VỤ NẶNG
        // ==================================

        public void EndWork()
        {
            if (activeTasks > 0)
                activeTasks--;

            if (activeTasks == 0)
            {
                progressBar.Visible = false;

                lblStatus.Text = "Sẵn sàng";
            }
        }

        // ==================================
        // 8. XÁC NHẬN THOÁT / ĐĂNG XUẤT
        // ==================================

        private void FrmMain_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            string message = LogoutRequested
                ? "Bạn có chắc chắn muốn đăng xuất?"
                : "Bạn có chắc chắn muốn thoát chương trình?";

            DialogResult result = MessageBox.Show(
                message,
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                e.Cancel = true;

                LogoutRequested = false;
            }
        }
    }
}
