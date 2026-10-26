using System;
using System.Windows.Forms;

namespace Lab1
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            UnlockForm unlock = new UnlockForm("data.bin");
            if (unlock.ShowDialog() != DialogResult.OK) {
                return;
            }
            CryptoDB db = unlock.db;
            unlock.Dispose();

            Application.Run(new FormLogin(db));
        }
    }
}
