
using System;
using System.Drawing;
using System.Windows.Forms;
using DeviceManagement.BUS;
using DeviceManagement.DTO;

namespace DeviceManagement.GUI
{
    public class frmStockMovement : Form
    {
        private ComboBox cboProduct;
        private ComboBox cboType;

        private NumericUpDown numQuantity;

        private Label lblStock;
        private Button btnSave;
        private Button btnRefresh;

        private DataGridView dgvMovements;

        private readonly DeviceBUS bus = new DeviceBUS();

        public event EventHandler InventoryChanged;

        public frmStockMovement()
        {
            InitializeComponent();

            Load += (s, e) => ReloadData();

            btnSave.Click += BtnSave_Click;

            btnRefresh.Click += (s, e) => ReloadData();

            cboProduct.SelectedIndexChanged += (s, e) =>
                UpdateStockLabel();
        }

        // ==================================
        // 1. GIAO DIỆN
        // ==================================

        private void InitializeComponent()
        {
            Name = "frmStockMovement";

            Text = "QUẢN LÝ NHẬP XUẤT KHO";

            Size = new Size(1050, 600);

            MinimumSize = new Size(750, 450);

            Font = new Font("Segoe UI", 10);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                Padding = new Padding(10)
            };

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 125));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Controls.Add(layout);

            var title = new Label
            {
                Text = "QUẢN LÝ NHẬP XUẤT KHO",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,

                Font = new Font(
                    "Segoe UI", 18, FontStyle.Bold),

                ForeColor = Color.White,
                BackColor = Color.FromArgb(25, 61, 102)
            };

            layout.Controls.Add(title, 0, 0);

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(5)
            };

            cboProduct = new ComboBox
            {
                Name = "cboProduct",
                Width = 235,

                DropDownStyle =
                    ComboBoxStyle.DropDownList,

                DisplayMember = "DeviceName",
                ValueMember = "DeviceId"
            };

            cboType = new ComboBox
            {
                Name = "cboType",
                Width = 125,

                DropDownStyle =
                    ComboBoxStyle.DropDownList
            };

            cboType.Items.AddRange(
                new string[] { "Nhập kho", "Xuất bán" });

            cboType.SelectedIndex = 0;

            numQuantity = new NumericUpDown
            {
                Name = "numQuantity",
                Minimum = 1,
                Maximum = int.MaxValue,
                Value = 1,
                Width = 90
            };

            lblStock = new Label
            {
                Text = "Tồn kho: 0",
                AutoSize = true,
                ForeColor = Color.DarkBlue,
                Margin = new Padding(8, 8, 8, 8)
            };

            btnSave = new Button
            {
                Name = "btnSave",
                Text = "Xác nhận",
                Width = 105,
                Height = 33,
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };

            btnRefresh = new Button
            {
                Text = "Làm mới",
                Width = 95,
                Height = 33
            };

            panel.Controls.Add(CreateLabel("Sản phẩm:"));
            panel.Controls.Add(cboProduct);

            panel.Controls.Add(CreateLabel("Giao dịch:"));
            panel.Controls.Add(cboType);

            panel.Controls.Add(CreateLabel("Số lượng:"));
            panel.Controls.Add(numQuantity);

            panel.Controls.Add(lblStock);
            panel.Controls.Add(btnSave);
            panel.Controls.Add(btnRefresh);

            layout.Controls.Add(panel, 0, 1);

            dgvMovements = new DataGridView
            {
                Name = "dgvMovements",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                MultiSelect = false,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BackgroundColor = Color.White,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvMovements.AutoGenerateColumns = false;

            AddColumn("Mã GD", "Mã giao dịch");
            AddColumn("Tên sản phẩm", "Tên sản phẩm");
            AddColumn("Loại giao dịch", "Loại giao dịch");
            AddColumn("Số lượng", "Số lượng");
            AddColumn("Đơn giá", "Đơn giá");
            AddColumn("Thời gian", "Thời gian");

            dgvMovements.Columns["Đơn giá"]
                .DefaultCellStyle.Format = "#,##0.## '₫'";

            dgvMovements.Columns["Đơn giá"]
                .DefaultCellStyle.FormatProvider = DeviceBUS.Vi;

            dgvMovements.Columns["Thời gian"]
                .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";

            dgvMovements.EnableHeadersVisualStyles = false;

            dgvMovements.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(25, 61, 102);

            dgvMovements.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvMovements.RowTemplate.Height = 32;

            layout.Controls.Add(dgvMovements, 0, 2);
        }

        private Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Margin = new Padding(5, 8, 0, 0)
            };
        }

        private void AddColumn(string header, string property)
        {
            dgvMovements.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = property,
                    HeaderText = header,
                    DataPropertyName = property
                });
        }

        // ==================================
        // 2. LOAD DỮ LIỆU
        // ==================================

        public void ReloadData()
        {
            btnSave.Enabled = false;

            try
            {
                int oldId = -1;

                var selected = cboProduct.SelectedItem as DeviceDTO;

                if (selected != null)
                    oldId = selected.DeviceId;

                cboProduct.DataSource = bus.GetAll();

                if (oldId > 0)
                {
                    for (int i = 0; i < cboProduct.Items.Count; i++)
                    {
                        var item =
                            cboProduct.Items[i] as DeviceDTO;

                        if (item != null && item.DeviceId == oldId)
                        {
                            cboProduct.SelectedIndex = i;
                            break;
                        }
                    }
                }

                dgvMovements.DataSource = bus.GetMovements();

                UpdateStockLabel();

                btnSave.Enabled = cboProduct.Items.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải dữ liệu!\n" + ex.Message);
            }
        }

        private void UpdateStockLabel()
        {
            var product = cboProduct.SelectedItem as DeviceDTO;

            lblStock.Text = product == null
                ? "Tồn kho: 0"
                : "Tồn kho: " + product.Quantity;
        }

        // ==================================
        // 3. XÁC NHẬN NHẬP XUẤT
        // ==================================

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var product = cboProduct.SelectedItem as DeviceDTO;

            if (product == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            string type =
                cboType.SelectedIndex == 0 ? "IN" : "OUT";

            int quantity = (int)numQuantity.Value;

            DialogResult result = MessageBox.Show(
                cboType.Text + " " + quantity +
                " sản phẩm " + product.DeviceName + "?",
                "Xác nhận giao dịch",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                bus.MoveStock(product.DeviceId, type, quantity);

                MessageBox.Show("Giao dịch thành công!");

                ReloadData();

                InventoryChanged?.Invoke(
                    this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
