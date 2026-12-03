
using System;
using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using DeviceManagement.DTO;
using DeviceManagement.BUS;

namespace DeviceManagement.GUI
{
    public class frmDeviceManager : Form
    {
        // ==================================
        // 1. KHAI BÁO CONTROL
        // ==================================

        private GroupBox grpInput;

        private TextBox txtDeviceId;
        private TextBox txtDeviceName;
        private ComboBox cboCategory;
        private TextBox txtPrice;
        private NumericUpDown numQuantity;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        private DataGridView dgvDevices;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblConnection;
        private ToolStripStatusLabel lblTotal;

        private readonly BindingSource bindingSource =
            new BindingSource();

        private readonly BindingSource editorSource =
            new BindingSource();

        private readonly ErrorProvider errorProvider =
            new ErrorProvider();

        private readonly DeviceBUS deviceBUS =
            new DeviceBUS();

        private BindingList<DeviceDTO> devices =
            new BindingList<DeviceDTO>();

        private DeviceEditorDTO editor =
            new DeviceEditorDTO();

        private DeviceDTO selectedDevice;

        private bool isChanging;

        // ==================================
        // 2. CONSTRUCTOR
        // ==================================

        public frmDeviceManager()
        {
            InitializeComponent();

            ConfigureDataGridView();

            ConfigureBinding();

            RegisterEvents();
        }

        // ==================================
        // 3. KHỞI TẠO GIAO DIỆN
        // ==================================

        private void InitializeComponent()
        {
            Name = "frmDeviceManager";

            Text = "Quản lý danh mục thiết bị điện tử";

            Size = new Size(1100, 750);

            MinimumSize = new Size(850, 550);

            StartPosition =FormStartPosition.CenterScreen;

            Font = new Font("Segoe UI", 10);

            BackColor =Color.FromArgb(237, 241, 245);

            AutoScaleMode = AutoScaleMode.Font;

            // LAYOUT CHÍNH

            TableLayoutPanel layout =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 4,
                    Padding = new Padding(12)
                };

            layout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute, 75));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute, 230));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute, 28));

            Controls.Add(layout);

            // TIÊU ĐỀ

            Label lblTitle = new Label
            {
                Text ="QUẢN LÝ DANH MỤC THIẾT BỊ ĐIỆN TỬ",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(25, 61, 102),

                TextAlign =
                    ContentAlignment.MiddleCenter
            };

            layout.Controls.Add(lblTitle, 0, 0);

            // GROUPBOX

            grpInput = new GroupBox
            {
                Name = "grpInput",
                Text = "THÔNG TIN THIẾT BỊ",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            layout.Controls.Add(grpInput, 0, 1);

            // LAYOUT NHẬP LIỆU

            TableLayoutPanel inputLayout =
                new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 4,
                    RowCount = 4
                };

            inputLayout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Absolute, 130));

            inputLayout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent, 50));

            inputLayout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Absolute, 130));

            inputLayout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent, 50));

            for (int i = 0; i < 3; i++)
            {
                inputLayout.RowStyles.Add(
                    new RowStyle(
                        SizeType.Absolute, 43));
            }

            inputLayout.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent, 100));

            grpInput.Controls.Add(inputLayout);

            // MÃ THIẾT BỊ

            txtDeviceId = new TextBox
            {
                Name = "txtDeviceId",

                ReadOnly = true,

                BackColor = Color.WhiteSmoke
            };

            // TÊN THIẾT BỊ

            txtDeviceName = new TextBox
            {
                Name = "txtDeviceName",

                MaxLength = 200
            };

            // LOẠI THIẾT BỊ

            cboCategory = new ComboBox
            {
                Name = "cboCategory",

                DropDownStyle =
                    ComboBoxStyle.DropDownList
            };

            cboCategory.Items.AddRange(
                DeviceBUS.Categories);

            cboCategory.SelectedIndex = -1;

            // ĐƠN GIÁ

            txtPrice = new TextBox
            {
                Name = "txtPrice"
            };

            // SỐ LƯỢNG TỒN

            numQuantity = new NumericUpDown
            {
                Name = "numQuantity",

                Minimum = 0,

                Maximum = int.MaxValue,

                DecimalPlaces = 0,

                ThousandsSeparator = true
            };

            // ĐƯA CONTROL VÀO FORM

            AddField(
                inputLayout,
                "Mã thiết bị:",
                txtDeviceId, 0, 0);

            AddField(
                inputLayout,
                "Tên thiết bị:",
                txtDeviceName, 2, 0);

            AddField(
                inputLayout,
                "Loại thiết bị:",
                cboCategory, 0, 1);

            AddField(
                inputLayout,
                "Đơn giá (VNĐ):",
                txtPrice, 2, 1);

            AddField(
                inputLayout,
                "Số lượng tồn:",
                numQuantity, 0, 2);

            // KHU VỰC BUTTON

            FlowLayoutPanel buttonPanel =
                new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,

                    WrapContents = false,

                    AutoScroll = true
                };

            btnAdd = CreateButton(
                "btnAdd",
                "Thêm mới",
                Color.SeaGreen);

            btnUpdate = CreateButton(
                "btnUpdate",
                "Cập nhật",
                Color.RoyalBlue);

            btnDelete = CreateButton(
                "btnDelete",
                "Xóa",
                Color.Firebrick);

            btnClear = CreateButton(
                "btnClear",
                "Làm mới",
                Color.SlateGray);

            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = false;

            buttonPanel.Controls.AddRange(
                new Control[]
                {
                    btnAdd,
                    btnUpdate,
                    btnDelete,
                    btnClear
                });

            inputLayout.Controls.Add(
                buttonPanel, 0, 3);

            inputLayout.SetColumnSpan(
                buttonPanel, 4);

            // DATAGRIDVIEW

            dgvDevices = new DataGridView
            {
                Name = "dgvDevices",

                Dock = DockStyle.Fill
            };

            layout.Controls.Add(
                dgvDevices, 0, 2);

            // STATUSSTRIP

            statusStrip = new StatusStrip
            {
                Dock = DockStyle.Fill,

                SizingGrip = false
            };

            lblConnection = new ToolStripStatusLabel
            {
                Text = "Chưa kết nối PostgreSQL",

                Spring = true,

                TextAlign =
                    ContentAlignment.MiddleLeft
            };

            lblTotal = new ToolStripStatusLabel
            {
                Text = "Tổng số thiết bị: 0"
            };

            statusStrip.Items.Add(lblConnection);

            statusStrip.Items.Add(lblTotal);

            layout.Controls.Add(
                statusStrip, 0, 3);

            // ERRORPROVIDER

            errorProvider.ContainerControl = this;

            errorProvider.BlinkStyle =
                ErrorBlinkStyle.NeverBlink;
        }

        // ==================================
        // 4. TẠO LABEL VÀ CONTROL
        // ==================================

        private void AddField(
            TableLayoutPanel panel,
            string text,
            Control control,
            int column,
            int row)
        {
            Label label = new Label
            {
                Text = text,

                Dock = DockStyle.Fill,

                TextAlign =
                    ContentAlignment.MiddleLeft
            };

            control.Dock = DockStyle.Fill;

            control.Margin =
                new Padding(3, 7, 25, 3);

            panel.Controls.Add(
                label, column, row);

            panel.Controls.Add(
                control, column + 1, row);
        }

        // ==================================
        // 5. TẠO BUTTON
        // ==================================

        private Button CreateButton(
            string name,
            string text,
            Color color)
        {
            Button button = new Button
            {
                Name = name,

                Text = text,

                Width = 115,

                Height = 36,

                BackColor = color,

                ForeColor = Color.White,

                FlatStyle = FlatStyle.Flat,

                Cursor = Cursors.Hand,

                Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold)
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        // ==================================
        // 6. CẤU HÌNH DATAGRIDVIEW
        // ==================================

        private void ConfigureDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;

            dgvDevices.ReadOnly = true;

            dgvDevices.AllowUserToAddRows = false;

            dgvDevices.AllowUserToDeleteRows = false;

            dgvDevices.AllowUserToResizeRows = false;

            dgvDevices.MultiSelect = false;

            dgvDevices.RowHeadersVisible = false;

            dgvDevices.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDevices.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDevices.BackgroundColor =
                Color.White;

            dgvDevices.BorderStyle =
                BorderStyle.FixedSingle;

            dgvDevices.RowTemplate.Height = 36;

            dgvDevices.EnableHeadersVisualStyles =
                false;

            dgvDevices.ColumnHeadersHeight = 42;

            dgvDevices.ColumnHeadersDefaultCellStyle
                .BackColor =
                    Color.FromArgb(25, 61, 102);

            dgvDevices.ColumnHeadersDefaultCellStyle
                .ForeColor = Color.White;

            dgvDevices.ColumnHeadersDefaultCellStyle
                .Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold);

            dgvDevices.DefaultCellStyle
                .SelectionBackColor =
                    Color.FromArgb(214, 232, 252);

            dgvDevices.DefaultCellStyle
                .SelectionForeColor = Color.Black;

            dgvDevices.AlternatingRowsDefaultCellStyle
                .BackColor =
                    Color.FromArgb(241, 245, 249);

            dgvDevices.Columns.Clear();

            // CỘT MÃ THIẾT BỊ

            dgvDevices.Columns.Add(
                CreateColumn(
                    "colDeviceId",
                    "Mã thiết bị",
                    "DeviceId",
                    12));

            // CỘT TÊN THIẾT BỊ

            dgvDevices.Columns.Add(
                CreateColumn(
                    "colDeviceName",
                    "Tên thiết bị",
                    "DeviceName",
                    33));

            // CỘT LOẠI THIẾT BỊ

            dgvDevices.Columns.Add(
                CreateColumn(
                    "colCategory",
                    "Loại thiết bị",
                    "Category",
                    20));

            // CỘT ĐƠN GIÁ

            DataGridViewTextBoxColumn colPrice =
                CreateColumn(
                    "colPrice",
                    "Đơn giá",
                    "Price",
                    22);

            colPrice.DefaultCellStyle.Format =
                "#,##0.## '₫'";

            colPrice.DefaultCellStyle.FormatProvider =
                DeviceBUS.Vi;

            colPrice.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgvDevices.Columns.Add(colPrice);

            // CỘT SỐ LƯỢNG

            DataGridViewTextBoxColumn colQuantity =
                CreateColumn(
                    "colQuantity",
                    "Số lượng",
                    "Quantity",
                    13);

            colQuantity.DefaultCellStyle.Format =
                "N0";

            colQuantity.DefaultCellStyle.FormatProvider =
                DeviceBUS.Vi;

            colQuantity.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvDevices.Columns.Add(colQuantity);
        }

        // ==================================
        // 7. TẠO CỘT THỦ CÔNG
        // ==================================

        private DataGridViewTextBoxColumn CreateColumn(
            string name,
            string header,
            string property,
            float weight)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,

                HeaderText = header,

                DataPropertyName = property,

                FillWeight = weight,

                ReadOnly = true,

                SortMode =
                    DataGridViewColumnSortMode.NotSortable
            };
        }

        // ==================================
        // 8. DATA BINDING HAI CHIỀU
        // ==================================

        private void ConfigureBinding()
        {
            bindingSource.DataSource = devices;

            dgvDevices.DataSource = bindingSource;

            editorSource.DataSource = editor;

            txtDeviceId.DataBindings.Add(
                "Text",
                editorSource,
                "DeviceId",
                true,
                DataSourceUpdateMode.Never);

            txtDeviceName.DataBindings.Add(
                "Text",
                editorSource,
                "DeviceName",
                true,
                DataSourceUpdateMode.OnPropertyChanged);

            cboCategory.DataBindings.Add(
                "SelectedIndex",
                editorSource,
                "CategoryIndex",
                true,
                DataSourceUpdateMode.OnPropertyChanged);

            txtPrice.DataBindings.Add(
                "Text",
                editorSource,
                "PriceText",
                true,
                DataSourceUpdateMode.OnPropertyChanged);

            numQuantity.DataBindings.Add(
                "Value",
                editorSource,
                "Quantity",
                true,
                DataSourceUpdateMode.OnPropertyChanged);
        }

        // ==================================
        // 9. ĐĂNG KÝ SỰ KIỆN
        // ==================================

        private void RegisterEvents()
        {
            Load += frmDeviceManager_Load;

            btnAdd.Click += btnAdd_Click;

            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click += btnDelete_Click;

            btnClear.Click += btnClear_Click;

            dgvDevices.SelectionChanged +=
                dgvDevices_SelectionChanged;

            dgvDevices.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    SelectDevice();
            };

            bindingSource.ListChanged +=
                bindingSource_ListChanged;
        }

        // ==================================
        // 10. LOAD FORM
        // ==================================

        private void frmDeviceManager_Load(
            object sender,
            EventArgs e)
        {
            try
            {
                isChanging = true;

                devices = deviceBUS.GetAll();

                bindingSource.DataSource = devices;

                lblConnection.Text =
                    "Đã kết nối PostgreSQL";

                lblConnection.ForeColor =
                    Color.DarkGreen;

                btnAdd.Enabled = true;

                UpdateStatus();

                ClearInputs();
            }
            catch (Exception ex)
            {
                lblConnection.Text =
                    "Kết nối PostgreSQL thất bại";

                lblConnection.ForeColor =
                    Color.Red;

                btnAdd.Enabled = false;

                btnUpdate.Enabled = false;

                btnDelete.Enabled = false;

                ShowError(
                    "Không thể kết nối cơ sở dữ liệu!\n"
                    + ex.Message);
            }
            finally
            {
                isChanging = false;
            }
        }

        // ==================================
        // 11. VALIDATION + ERRORPROVIDER
        // ==================================

        private bool ValidateInputs(
            out DeviceDTO device)
        {
            errorProvider.Clear();

            // Đồng bộ Control về Editor

            ValidateChildren();

            txtDeviceName.DataBindings["Text"]
                .WriteValue();

            cboCategory.DataBindings["SelectedIndex"]
                .WriteValue();

            txtPrice.DataBindings["Text"]
                .WriteValue();

            numQuantity.DataBindings["Value"]
                .WriteValue();

            editorSource.EndEdit();

            var errors =
                deviceBUS.Validate(editor, out device);

            foreach (var error in errors)
            {
                switch (error.Key)
                {
                    case "DeviceName":

                        errorProvider.SetError(
                            txtDeviceName,
                            error.Value);

                        break;

                    case "Category":

                        errorProvider.SetError(
                            cboCategory,
                            error.Value);

                        break;

                    case "Price":

                        errorProvider.SetError(
                            txtPrice,
                            error.Value);

                        break;

                    case "Quantity":

                        errorProvider.SetError(
                            numQuantity,
                            error.Value);

                        break;
                }
            }

            return errors.Count == 0;
        }

        // ==================================
        // 12. THÊM THIẾT BỊ
        // ==================================

        private void btnAdd_Click(
            object sender,
            EventArgs e)
        {
            DeviceDTO device;

            if (!ValidateInputs(out device))
                return;

            try
            {
                // Lưu PostgreSQL và lấy mã tự động

                device.DeviceId =
                    deviceBUS.Add(device);

                isChanging = true;

                // BindingList tự cập nhật Grid

                devices.Add(device);

                ClearInputs();

                MessageBox.Show(
                    "Thêm thiết bị thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(
                    "Không thể thêm thiết bị!\n"
                    + ex.Message);
            }
            finally
            {
                isChanging = false;
            }
        }

        // ==================================
        // 13. CẬP NHẬT THIẾT BỊ
        // ==================================

        private void btnUpdate_Click(
            object sender,
            EventArgs e)
        {
            if (selectedDevice == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn thiết bị cần cập nhật!");

                return;
            }

            DeviceDTO device;

            if (!ValidateInputs(out device))
                return;

            DeviceDTO currentDevice =
                selectedDevice;

            device.DeviceId =
                currentDevice.DeviceId;

            try
            {
                // Cập nhật PostgreSQL

                bool result =
                    deviceBUS.Update(device);

                if (!result)
                {
                    ShowError(
                        "Không tìm thấy thiết bị trong CSDL!");

                    return;
                }

                isChanging = true;

                // Cập nhật đối tượng BindingList
                // INotifyPropertyChanged tự cập nhật Grid

                currentDevice.DeviceName =
                    device.DeviceName;

                currentDevice.Category =
                    device.Category;

                currentDevice.Price =
                    device.Price;

                currentDevice.Quantity =
                    device.Quantity;

                ClearInputs();

                MessageBox.Show(
                    "Cập nhật thiết bị thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(
                    "Không thể cập nhật thiết bị!\n"
                    + ex.Message);
            }
            finally
            {
                isChanging = false;
            }
        }

        // ==================================
        // 14. XÓA THIẾT BỊ
        // ==================================

        private void btnDelete_Click(
            object sender,
            EventArgs e)
        {
            if (selectedDevice == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn thiết bị cần xóa!");

                return;
            }

            DeviceDTO currentDevice =
                selectedDevice;

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa thiết bị:\n"
                + currentDevice.DeviceName + "?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                // Xóa PostgreSQL

                if (!deviceBUS.Delete(
                    currentDevice.DeviceId))
                {
                    ShowError(
                        "Không tìm thấy thiết bị trong CSDL!");

                    return;
                }

                isChanging = true;

                // Xóa khỏi BindingList

                devices.Remove(currentDevice);

                ClearInputs();

                MessageBox.Show(
                    "Xóa thiết bị thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(
                    "Không thể xóa thiết bị!\n"
                    + ex.Message);
            }
            finally
            {
                isChanging = false;
            }
        }

        // ==================================
        // 15. SỰ KIỆN CHỌN DÒNG
        // ==================================

        private void dgvDevices_SelectionChanged(
            object sender,
            EventArgs e)
        {
            SelectDevice();
        }

        private void SelectDevice()
        {
            if (isChanging)
                return;

            if (dgvDevices.SelectedRows.Count == 0)
            {
                selectedDevice = null;

                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;

                return;
            }

            DeviceDTO device =
                dgvDevices.SelectedRows[0]
                    .DataBoundItem as DeviceDTO;

            if (device == null)
                return;

            if (ReferenceEquals(device, selectedDevice))
                return;

            selectedDevice = device;

            editor = new DeviceEditorDTO
            {
                DeviceId =
                    device.DeviceId.ToString(),

                DeviceName =
                    device.DeviceName,

                CategoryIndex =
                    Array.IndexOf(
                        DeviceBUS.Categories,
                        device.Category),

                PriceText =
                    device.Price.ToString(
                        "0.##", DeviceBUS.Vi),

                Quantity =
                    device.Quantity
            };

            // BindingSource đổ dữ liệu lên Control

            editorSource.DataSource = editor;

            editorSource.ResetBindings(false);

            errorProvider.Clear();

            btnUpdate.Enabled = true;

            btnDelete.Enabled = true;
        }

        // ==================================
        // 16. LÀM MỚI / HỦY
        // ==================================

        private void btnClear_Click(
            object sender,
            EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            bool previousState = isChanging;

            isChanging = true;

            try
            {
                selectedDevice = null;

                dgvDevices.CurrentCell = null;

                dgvDevices.ClearSelection();

                editor = new DeviceEditorDTO();

                editorSource.DataSource = editor;

                editorSource.ResetBindings(false);

                errorProvider.Clear();

                btnUpdate.Enabled = false;

                btnDelete.Enabled = false;

                txtDeviceName.Focus();
            }
            finally
            {
                isChanging = previousState;
            }
        }

        // ==================================
        // 17. CẬP NHẬT STATUSSTRIP
        // ==================================

        private void bindingSource_ListChanged(
            object sender,
            ListChangedEventArgs e)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            lblTotal.Text = "Tổng số thiết bị: " + devices.Count;
        }

        // ==================================
        // 18. THÔNG BÁO LỖI
        // ==================================

        private void ShowError(string message)
        {
            MessageBox.Show(
                message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // ==================================
        // 19. GIẢI PHÓNG TÀI NGUYÊN
        // ==================================
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                bindingSource.ListChanged -= bindingSource_ListChanged;
                if (dgvDevices != null)
                {
                    dgvDevices.SelectionChanged -= dgvDevices_SelectionChanged;
                    dgvDevices.DataSource = null;
                }
                bindingSource.Dispose();
                editorSource.Dispose();
                errorProvider.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
