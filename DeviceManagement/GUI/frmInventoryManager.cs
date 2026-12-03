
using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using DeviceManagement.DTO;
using DeviceManagement.BUS;

namespace DeviceManagement.GUI
{
    public class frmInventoryManager : Form
    {
        private TextBox txtDeviceId;
        private TextBox txtDeviceName;
        private TextBox txtPrice;

        private ComboBox cboCategory;
        private NumericUpDown numQuantity;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnChooseImage;

        private PictureBox picProductImage;
        private Label lblImagePath;

        private DataGridView dgvDevices;

        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private StatusStrip statusStrip;

        private ToolStripStatusLabel lblTotalQuantity;
        private ToolStripStatusLabel lblTotalValue;
        private ToolStripStatusLabel lblTime;

        private readonly Timer clockTimer = new Timer();

        private readonly BindingSource bindingSource =
            new BindingSource();

        private readonly BindingSource editorSource =
            new BindingSource();

        private readonly ErrorProvider errorProvider =
            new ErrorProvider();

        private readonly DeviceBUS deviceBUS = new DeviceBUS();
        private readonly CsvBUS csvBUS = new CsvBUS();

        private BindingList<DeviceDTO> devices =
            new BindingList<DeviceDTO>();

        private DeviceEditorDTO editor = new DeviceEditorDTO();

        private DeviceDTO selectedDevice;

        private string imagePath = "";

        private bool isChanging;
        private bool dataLoaded;

        public event EventHandler InventoryChanged;

        // ==================================
        // CONSTRUCTOR
        // ==================================

        public frmInventoryManager() : this(true)
        {
        }

        protected frmInventoryManager(bool confirmExit)
        {
            InitializeComponent();
            ConfigureGrid();
            ConfigureBinding();
            RegisterEvents();

            if (confirmExit)
                FormClosing += ConfirmClosing;
        }

        // ==================================
        // 1. GIAO DIỆN CHÍNH
        // ==================================

        private void InitializeComponent()
        {
            Name = "frmInventoryManager";
            Text = "QUẢN LÝ KHO VÀ XUẤT BÁO CÁO";

            Size = new Size(1200, 750);
            MinimumSize = new Size(950, 550);

            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(237, 241, 245);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 225));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Controls.Add(layout);

            CreateMenu(layout);
            CreateToolStrip(layout);
            CreateInputArea(layout);
            CreateStatusStrip(layout);

            dgvDevices = new DataGridView
            {
                Name = "dgvDevices",
                Dock = DockStyle.Fill,
                Margin = new Padding(10)
            };

            layout.Controls.Add(dgvDevices, 0, 3);

            errorProvider.ContainerControl = this;
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        // ==================================
        // 2. MENU STRIP
        // ==================================

        private void CreateMenu(TableLayoutPanel layout)
        {
            menuStrip = new MenuStrip
            {
                Dock = DockStyle.Fill,
                AllowMerge = false
            };

            var system = new ToolStripMenuItem("System");
            var tools = new ToolStripMenuItem("Tools");

            var openItem = new ToolStripMenuItem(
                "Open File", null, (s, e) => ImportCsv());

            openItem.ShortcutKeys = Keys.Control | Keys.O;

            var saveItem = new ToolStripMenuItem(
                "Save Report", null, (s, e) => ExportCsv());

            saveItem.ShortcutKeys = Keys.Control | Keys.S;

            system.DropDownItems.Add(openItem);
            system.DropDownItems.Add(saveItem);
            system.DropDownItems.Add(new ToolStripSeparator());

            system.DropDownItems.Add(
                new ToolStripMenuItem(
                    "Exit", null, (s, e) => Close()));

            tools.DropDownItems.Add(
                new ToolStripMenuItem(
                    "Import CSV", null, (s, e) => ImportCsv()));

            tools.DropDownItems.Add(
                new ToolStripMenuItem(
                    "Export CSV", null, (s, e) => ExportCsv()));

            menuStrip.Items.Add(system);
            menuStrip.Items.Add(tools);

            MainMenuStrip = menuStrip;

            layout.Controls.Add(menuStrip, 0, 0);
        }

        // ==================================
        // 3. TOOL STRIP
        // ==================================

        private void CreateToolStrip(TableLayoutPanel layout)
        {
            toolStrip = new ToolStrip
            {
                Dock = DockStyle.Fill,
                GripStyle = ToolStripGripStyle.Hidden,
                ImageScalingSize = new Size(24, 24),
                AllowMerge = false
            };

            AddToolButton("Open File",
                SystemIcons.Application, (s, e) => ImportCsv());

            AddToolButton("Save Report",
                SystemIcons.Information, (s, e) => ExportCsv());

            toolStrip.Items.Add(new ToolStripSeparator());

            AddToolButton("Import CSV",
                SystemIcons.Shield, (s, e) => ImportCsv());

            AddToolButton("Export CSV",
                SystemIcons.Asterisk, (s, e) => ExportCsv());

            toolStrip.Items.Add(new ToolStripSeparator());

            AddToolButton("Exit",
                SystemIcons.Error, (s, e) => Close());

            layout.Controls.Add(toolStrip, 0, 1);
        }

        private void AddToolButton(
            string text, Icon icon, EventHandler handler)
        {
            var button = new ToolStripButton
            {
                Text = text,
                Image = icon.ToBitmap(),

                DisplayStyle =
                    ToolStripItemDisplayStyle.ImageAndText
            };

            button.Click += handler;

            toolStrip.Items.Add(button);
        }

        // ==================================
        // 4. KHU VỰC NHẬP LIỆU
        // ==================================

        private void CreateInputArea(TableLayoutPanel layout)
        {
            var inputPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10, 5, 10, 5)
            };

            inputPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 74));

            inputPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 26));

            layout.Controls.Add(inputPanel, 0, 2);

            var group = new GroupBox
            {
                Text = "THÔNG TIN SẢN PHẨM",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8)
            };

            inputPanel.Controls.Add(group, 0, 0);

            var fields = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 4
            };

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110));

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110));

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            for (int i = 0; i < 3; i++)
                fields.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 42));

            fields.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            group.Controls.Add(fields);

            txtDeviceId = new TextBox
            {
                Name = "txtDeviceId",
                ReadOnly = true
            };

            txtDeviceName = new TextBox
            {
                Name = "txtDeviceName",
                MaxLength = 200
            };

            txtPrice = new TextBox
            {
                Name = "txtPrice"
            };

            cboCategory = new ComboBox
            {
                Name = "cboCategory",

                DropDownStyle =
                    ComboBoxStyle.DropDownList
            };

            cboCategory.Items.AddRange(DeviceBUS.Categories);

            numQuantity = new NumericUpDown
            {
                Name = "numQuantity",
                Minimum = 0,
                Maximum = int.MaxValue,
                DecimalPlaces = 0,
                ThousandsSeparator = true
            };

            AddField(fields, "Mã thiết bị:", txtDeviceId, 0, 0);
            AddField(fields, "Tên thiết bị:", txtDeviceName, 2, 0);
            AddField(fields, "Loại thiết bị:", cboCategory, 0, 1);
            AddField(fields, "Đơn giá:", txtPrice, 2, 1);
            AddField(fields, "Số lượng:", numQuantity, 0, 2);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true
            };

            btnAdd = CreateButton(
                "btnAdd", "Thêm mới", Color.SeaGreen);

            btnUpdate = CreateButton(
                "btnUpdate", "Cập nhật", Color.RoyalBlue);

            btnDelete = CreateButton(
                "btnDelete", "Xóa", Color.Firebrick);

            btnClear = CreateButton(
                "btnClear", "Làm mới", Color.SlateGray);

            btnAdd.Enabled = false;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            buttons.Controls.AddRange(new Control[]
            {
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            fields.Controls.Add(buttons, 0, 3);
            fields.SetColumnSpan(buttons, 4);

            CreateImageArea(inputPanel);
        }

        private void AddField(
            TableLayoutPanel panel,
            string title,
            Control control,
            int column,
            int row)
        {
            var label = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,

                TextAlign =
                    ContentAlignment.MiddleLeft
            };

            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(3, 7, 23, 3);

            panel.Controls.Add(label, column, row);
            panel.Controls.Add(control, column + 1, row);
        }

        private Button CreateButton(
            string name, string text, Color color)
        {
            var button = new Button
            {
                Name = name,
                Text = text,
                Width = 105,
                Height = 34,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        // ==================================
        // 5. PICTURE BOX
        // ==================================

        private void CreateImageArea(TableLayoutPanel parent)
        {
            var groupImage = new GroupBox
            {
                Text = "ẢNH SẢN PHẨM",
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            var imageLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1
            };

            imageLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            imageLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 25));

            imageLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 35));

            picProductImage = new PictureBox
            {
                Name = "picProductImage",
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke
            };

            lblImagePath = new Label
            {
                Text = "Chưa chọn ảnh",
                Dock = DockStyle.Fill,
                AutoEllipsis = true,

                TextAlign =
                    ContentAlignment.MiddleCenter
            };

            btnChooseImage = new Button
            {
                Name = "btnChooseImage",
                Text = "Chọn ảnh",
                Dock = DockStyle.Fill
            };

            imageLayout.Controls.Add(picProductImage, 0, 0);
            imageLayout.Controls.Add(lblImagePath, 0, 1);
            imageLayout.Controls.Add(btnChooseImage, 0, 2);

            groupImage.Controls.Add(imageLayout);

            parent.Controls.Add(groupImage, 1, 0);
        }

        // ==================================
        // 6. STATUS STRIP
        // ==================================

        private void CreateStatusStrip(TableLayoutPanel layout)
        {
            statusStrip = new StatusStrip
            {
                Dock = DockStyle.Fill,
                SizingGrip = false
            };

            lblTotalQuantity = new ToolStripStatusLabel(
                "Tổng số lượng: 0");

            lblTotalValue = new ToolStripStatusLabel(
                "Tổng giá trị kho: 0 ₫");

            lblTime = new ToolStripStatusLabel
            {
                Spring = true,

                TextAlign =
                    ContentAlignment.MiddleRight
            };

            statusStrip.Items.Add(lblTotalQuantity);
            statusStrip.Items.Add(lblTotalValue);
            statusStrip.Items.Add(lblTime);

            layout.Controls.Add(statusStrip, 0, 4);

            clockTimer.Interval = 1000;

            clockTimer.Tick += (s, e) =>
            {
                lblTime.Text = DateTime.Now.ToString(
                    "dd/MM/yyyy HH:mm:ss");
            };

            lblTime.Text = DateTime.Now.ToString(
                "dd/MM/yyyy HH:mm:ss");

            clockTimer.Start();
        }

        // ==================================
        // 7. CẤU HÌNH GRID
        // ==================================

        private void ConfigureGrid()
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

            dgvDevices.BackgroundColor = Color.White;
            dgvDevices.RowTemplate.Height = 35;

            dgvDevices.EnableHeadersVisualStyles = false;

            dgvDevices.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(25, 61, 102);

            dgvDevices.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvDevices.ColumnHeadersHeight = 40;

            dgvDevices.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(214, 232, 252);

            dgvDevices.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvDevices.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(241, 245, 249);

            AddColumn("Mã", "DeviceId", 9);
            AddColumn("Tên sản phẩm", "DeviceName", 26);
            AddColumn("Loại", "Category", 16);
            AddColumn("Đơn giá", "Price", 17);
            AddColumn("Số lượng", "Quantity", 10);
            AddColumn("Đường dẫn ảnh", "ImagePath", 22);

            dgvDevices.Columns["Price"]
                .DefaultCellStyle.Format = "#,##0.## '₫'";

            dgvDevices.Columns["Price"]
                .DefaultCellStyle.FormatProvider = DeviceBUS.Vi;

            dgvDevices.Columns["Price"]
                .DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
        }

        private void AddColumn(
            string header, string property, float weight)
        {
            dgvDevices.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = property,
                    HeaderText = header,
                    DataPropertyName = property,
                    FillWeight = weight,
                    ReadOnly = true,

                    SortMode =
                        DataGridViewColumnSortMode.NotSortable
                });
        }

        // ==================================
        // 8. DATA BINDING
        // ==================================

        private void ConfigureBinding()
        {
            bindingSource.DataSource = devices;

            dgvDevices.DataSource = bindingSource;

            editorSource.DataSource = editor;

            txtDeviceId.DataBindings.Add(
                "Text", editorSource, "DeviceId",
                true, DataSourceUpdateMode.Never);

            txtDeviceName.DataBindings.Add(
                "Text", editorSource, "DeviceName",
                true, DataSourceUpdateMode.OnPropertyChanged);

            cboCategory.DataBindings.Add(
                "SelectedIndex", editorSource, "CategoryIndex",
                true, DataSourceUpdateMode.OnPropertyChanged);

            txtPrice.DataBindings.Add(
                "Text", editorSource, "PriceText",
                true, DataSourceUpdateMode.OnPropertyChanged);

            numQuantity.DataBindings.Add(
                "Value", editorSource, "Quantity",
                true, DataSourceUpdateMode.OnPropertyChanged);
        }

        // ==================================
        // 9. ĐĂNG KÝ SỰ KIỆN
        // ==================================

        private void RegisterEvents()
        {
            Load += (s, e) => ReloadData();

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;

            btnClear.Click += (s, e) => ClearInputs();

            btnChooseImage.Click += BtnChooseImage_Click;

            dgvDevices.SelectionChanged += Grid_SelectionChanged;

            dgvDevices.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    SelectDevice();
            };

            bindingSource.ListChanged += BindingSource_ListChanged;
        }

        // ==================================
        // 10. LOAD DỮ LIỆU
        // ==================================

        public bool ReloadData()
        {
            try
            {
                isChanging = true;

                devices = deviceBUS.GetAll();

                bindingSource.DataSource = devices;

                dataLoaded = true;

                UpdateStatus();

                ClearInputs();

                return true;
            }
            catch (Exception ex)
            {
                dataLoaded = false;

                ClearInputs();

                ShowError("Không thể tải kho hàng!\n" + ex.Message);

                return false;
            }
            finally
            {
                isChanging = false;
            }
        }

        // ==================================
        // 11. VALIDATION
        // ==================================

        private bool ReadInputs(out DeviceDTO device)
        {
            errorProvider.Clear();

            ValidateChildren();

            txtDeviceName.DataBindings["Text"].WriteValue();

            cboCategory.DataBindings["SelectedIndex"].WriteValue();

            txtPrice.DataBindings["Text"].WriteValue();

            numQuantity.DataBindings["Value"].WriteValue();

            editorSource.EndEdit();

            var errors = deviceBUS.Validate(editor, out device);

            foreach (var error in errors)
            {
                switch (error.Key)
                {
                    case "DeviceName":
                        errorProvider.SetError(
                            txtDeviceName, error.Value);
                        break;

                    case "Category":
                        errorProvider.SetError(
                            cboCategory, error.Value);
                        break;

                    case "Price":
                        errorProvider.SetError(
                            txtPrice, error.Value);
                        break;

                    case "Quantity":
                        errorProvider.SetError(
                            numQuantity, error.Value);
                        break;
                }
            }

            if (errors.Count > 0)
                return false;

            device.ImagePath = imagePath;

            return true;
        }

        // ==================================
        // 12. THÊM SẢN PHẨM
        // ==================================

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            DeviceDTO device;

            if (!ReadInputs(out device))
                return;

            try
            {
                device.DeviceId = deviceBUS.Add(device);

                isChanging = true;

                devices.Add(device);

                ClearInputs();

                MessageBox.Show("Thêm sản phẩm thành công!");

                NotifyInventoryChanged();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            finally
            {
                isChanging = false;
            }
        }

        // ==================================
        // 13. CẬP NHẬT SẢN PHẨM
        // ==================================

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedDevice == null)
                return;

            DeviceDTO device;

            if (!ReadInputs(out device))
                return;

            DeviceDTO current = selectedDevice;

            device.DeviceId = current.DeviceId;

            try
            {
                if (!deviceBUS.Update(device, true))
                    throw new Exception(
                        "Không tìm thấy sản phẩm!");

                isChanging = true;

                current.DeviceName = device.DeviceName;
                current.Category = device.Category;
                current.Price = device.Price;
                current.Quantity = device.Quantity;
                current.ImagePath = device.ImagePath;

                ClearInputs();

                MessageBox.Show("Cập nhật thành công!");

                NotifyInventoryChanged();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            finally
            {
                isChanging = false;
            }
        }

        // ==================================
        // 14. XÓA SẢN PHẨM
        // ==================================

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDevice == null)
                return;

            DeviceDTO current = selectedDevice;

            DialogResult result = MessageBox.Show(
                "Bạn có muốn xóa " + current.DeviceName + "?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                if (!deviceBUS.Delete(current.DeviceId))
                    throw new Exception("Sản phẩm không tồn tại!");

                isChanging = true;

                devices.Remove(current);

                ClearInputs();

                MessageBox.Show("Xóa thành công!");

                NotifyInventoryChanged();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            finally
            {
                isChanging = false;
            }
        }

        // ==================================
        // 15. CHỌN DÒNG TRÊN GRID
        // ==================================

        private void Grid_SelectionChanged(
            object sender, EventArgs e)
        {
            SelectDevice();
        }

        private void SelectDevice()
        {
            if (isChanging || !dataLoaded)
                return;

            if (dgvDevices.SelectedRows.Count == 0)
            {
                selectedDevice = null;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                return;
            }

            var device = dgvDevices.SelectedRows[0]
                .DataBoundItem as DeviceDTO;

            if (device == null ||
                ReferenceEquals(device, selectedDevice))
                return;

            selectedDevice = device;

            editor = new DeviceEditorDTO
            {
                DeviceId = device.DeviceId.ToString(),
                DeviceName = device.DeviceName,

                CategoryIndex = Array.IndexOf(
                    DeviceBUS.Categories, device.Category),

                PriceText = device.Price.ToString(
                    "0.##", DeviceBUS.Vi),

                Quantity = device.Quantity
            };

            editorSource.DataSource = editor;
            editorSource.ResetBindings(false);

            imagePath = device.ImagePath ?? "";

            LoadPreview(imagePath, false);

            errorProvider.Clear();

            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        // ==================================
        // 16. OPEN FILE DIALOG CHỌN ẢNH
        // ==================================

        private void BtnChooseImage_Click(
            object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Chọn ảnh sản phẩm";

                dialog.Filter =
                    "Image Files (*.jpg;*.png;*.bmp)|" +
                    "*.jpg;*.png;*.bmp";

                dialog.Multiselect = false;
                dialog.CheckFileExists = true;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    if (LoadPreview(dialog.FileName, true))
                        imagePath = dialog.FileName;
                }
            }
        }

        private bool LoadPreview(string path, bool showError)
        {
            Image newImage = null;

            try
            {
                if (!string.IsNullOrWhiteSpace(path))
                {
                    using (var stream = File.OpenRead(path))
                    using (var original = Image.FromStream(stream))
                    {
                        // Sao chép ảnh để không khóa file gốc.
                        newImage = new Bitmap(original);
                    }
                }

                ReplaceImage(newImage);

                lblImagePath.Text =
                    string.IsNullOrWhiteSpace(path)
                    ? "Chưa chọn ảnh"
                    : Path.GetFileName(path);

                return true;
            }
            catch (Exception ex)
            {
                if (newImage != null)
                    newImage.Dispose();

                if (showError)
                {
                    ShowError("Không mở được ảnh!\n" + ex.Message);
                }
                else
                {
                    ReplaceImage(null);

                    lblImagePath.Text =
                        "Không tìm thấy ảnh";
                }

                return false;
            }
        }

        private void ReplaceImage(Image image)
        {
            Image oldImage = picProductImage.Image;

            picProductImage.Image = image;

            if (oldImage != null)
                oldImage.Dispose();
        }

        // ==================================
        // 17. SAVE FILE DIALOG - EXPORT CSV
        // ==================================

        private void ExportCsv()
        {
            if (!dataLoaded)
            {
                ShowError("Chưa tải được dữ liệu kho!");
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Xuất báo cáo kho";

                dialog.Filter = "CSV Files (*.csv)|*.csv";

                dialog.DefaultExt = "csv";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;

                dialog.FileName =
                    "BaoCaoKho_" +
                    DateTime.Now.ToString("yyyyMMdd") + ".csv";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    csvBUS.Export(dialog.FileName, devices);

                    MessageBox.Show(
                        "Xuất CSV thành công!\n" + dialog.FileName,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    ShowError("Lỗi xuất CSV!\n" + ex.Message);
                }
            }
        }

        // ==================================
        // 18. OPEN FILE DIALOG - IMPORT CSV
        // ==================================

        private void ImportCsv()
        {
            if (!dataLoaded)
            {
                ShowError("Chưa tải được dữ liệu kho!");
                return;
            }

            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Nhập dữ liệu CSV";

                dialog.Filter = "CSV Files (*.csv)|*.csv";

                dialog.CheckFileExists = true;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    var products = csvBUS.ReadCsv(dialog.FileName);

                    if (products.Count == 0)
                    {
                        MessageBox.Show("CSV không có sản phẩm!");
                        return;
                    }

                    DialogResult result = MessageBox.Show(
                        "Thêm " + products.Count +
                        " sản phẩm từ CSV vào kho hiện tại?\n" +
                        "Các sản phẩm sẽ được cấp mã mới.",
                        "Xác nhận Import",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result != DialogResult.Yes)
                        return;

                    deviceBUS.ImportProducts(products);

                    bool loaded = ReloadData();

                    MessageBox.Show(
                        "Đã lưu " + products.Count +
                        " sản phẩm vào PostgreSQL!" +
                        (loaded ? "" : "\nCần tải lại danh sách."));

                    NotifyInventoryChanged();
                }
                catch (Exception ex)
                {
                    ShowError("Lỗi Import CSV!\n" + ex.Message);
                }
            }
        }

        // ==================================
        // 19. TỰ ĐỘNG CẬP NHẬT STATUS STRIP
        // ==================================

        private void BindingSource_ListChanged(
            object sender, ListChangedEventArgs e)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            long totalQuantity =
                devices.Sum(p => (long)p.Quantity);

            decimal totalValue =
                devices.Sum(p => p.TotalValue);

            lblTotalQuantity.Text =
                "Tổng số lượng: " +
                totalQuantity.ToString("N0", DeviceBUS.Vi);

            lblTotalValue.Text =
                "   |   Tổng giá trị kho: " +
                totalValue.ToString("#,##0.## '₫'", DeviceBUS.Vi);
        }

        // ==================================
        // 20. LÀM MỚI FORM
        // ==================================

        private void ClearInputs()
        {
            bool previous = isChanging;

            isChanging = true;

            try
            {
                selectedDevice = null;

                dgvDevices.CurrentCell = null;
                dgvDevices.ClearSelection();

                editor = new DeviceEditorDTO();

                editorSource.DataSource = editor;
                editorSource.ResetBindings(false);

                imagePath = "";

                LoadPreview("", false);

                errorProvider.Clear();

                btnAdd.Enabled = dataLoaded;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
            finally
            {
                isChanging = previous;
            }
        }

        private void NotifyInventoryChanged()
        {
            InventoryChanged?.Invoke(this, EventArgs.Empty);
        }

        // ==================================
        // 21. XÁC NHẬN THOÁT
        // ==================================

        private void ConfirmClosing(
            object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(
                message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // ==================================
        // 22. GIẢI PHÓNG TÀI NGUYÊN
        // ==================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                clockTimer.Stop();
                clockTimer.Dispose();

                bindingSource.ListChanged -=
                    BindingSource_ListChanged;

                if (dgvDevices != null)
                {
                    dgvDevices.SelectionChanged -=
                        Grid_SelectionChanged;

                    dgvDevices.DataSource = null;
                }

                if (picProductImage != null)
                    ReplaceImage(null);

                bindingSource.Dispose();
                editorSource.Dispose();
                errorProvider.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
