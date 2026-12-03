
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DeviceManagement.GUI
{
    public class frmLogin : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;

        public string CurrentUser { get; private set; }

        public frmLogin()
        {
            Text = "Đăng nhập hệ thống";

            ClientSize = new Size(420, 320);

            StartPosition = FormStartPosition.CenterScreen;

            FormBorderStyle = FormBorderStyle.FixedDialog;

            MaximizeBox = false;
            MinimizeBox = false;

            BackColor = Color.White;

            Font = new Font("Segoe UI", 11);

            var title = new Label
            {
                Text = "ĐĂNG NHẬP HỆ THỐNG",
                Location = new Point(20, 20),
                Size = new Size(380, 50),

                Font = new Font(
                    "Segoe UI", 18, FontStyle.Bold),

                ForeColor = Color.White,
                BackColor = Color.FromArgb(25, 61, 102),

                TextAlign =
                    ContentAlignment.MiddleCenter
            };

            var lblUsername = new Label
            {
                Text = "Tên đăng nhập",
                Location = new Point(40, 90),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Name = "txtUsername",
                Location = new Point(40, 118),
                Width = 340
            };

            var lblPassword = new Label
            {
                Text = "Mật khẩu",
                Location = new Point(40, 160),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Name = "txtPassword",
                Location = new Point(40, 188),
                Width = 340,
                UseSystemPasswordChar = true
            };

            btnLogin = new Button
            {
                Name = "btnLogin",
                Text = "Đăng nhập",
                Location = new Point(40, 240),
                Size = new Size(160, 40),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnExit = new Button
            {
                Text = "Thoát",
                Location = new Point(220, 240),
                Size = new Size(160, 40),
                DialogResult = DialogResult.Cancel
            };

            btnLogin.Click += BtnLogin_Click;

            AcceptButton = btnLogin;
            CancelButton = btnExit;

            Controls.AddRange(new Control[]
            {
                title,
                lblUsername,
                txtUsername,
                lblPassword,
                txtPassword,
                btnLogin,
                btnExit
            });
        }

        private void BtnLogin_Click(
            object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "admin" &&
                password == "123456")
            {
                CurrentUser = username;

                DialogResult = DialogResult.OK;

                Close();
            }
            else
            {
                MessageBox.Show(
                    "Sai tên đăng nhập hoặc mật khẩu!",
                    "Đăng nhập thất bại",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Clear();

                txtPassword.Focus();
            }
        }
    }
}
