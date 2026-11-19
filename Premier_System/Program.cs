using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Premier_System
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new PremierApplicationContext());
        }
    }

    internal sealed class PremierApplicationContext : ApplicationContext
    {
        public PremierApplicationContext() { ShowLogin(); }

        private void ShowLogin()
        {
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK || UserSession.Current == null)
                {
                    ExitThread();
                    return;
                }
            }

            var dashboard = new MainDashboard();
            dashboard.LogoutRequested += (sender, args) => MainForm = null;
            dashboard.FormClosed += (sender, args) =>
            {
                if (UserSession.Current == null) ShowLogin();
                else ExitThread();
            };
            MainForm = dashboard;
            dashboard.Show();
        }
    }
}
