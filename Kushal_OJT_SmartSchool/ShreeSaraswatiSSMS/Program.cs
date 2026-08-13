using System;
using System.Windows.Forms;
using ShreeSaraswatiSSMS.Data;
using ShreeSaraswatiSSMS.Forms;

namespace ShreeSaraswatiSSMS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Db.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to initialize the school database:\n" + ex.Message,
                    "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(new LoginForm());
        }
    }
}
