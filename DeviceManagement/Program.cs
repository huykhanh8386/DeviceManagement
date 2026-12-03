using System;
using System.Windows.Forms;
using DeviceManagement.GUI;

namespace DeviceManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                string username;

                using (var login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;

                    username = login.CurrentUser;
                }

                bool logout;

                using (var main = new frmMain(username))
                {
                    Application.Run(main);

                    logout = main.LogoutRequested;
                }

                if (!logout)
                    break;

                // Nếu đăng xuất thì quay về Form đăng nhập.
            }
        }
    }
}
