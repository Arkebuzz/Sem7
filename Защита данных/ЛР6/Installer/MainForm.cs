using Microsoft.Win32;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Installer {
    public partial class MainForm : Form {
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.I4)]
        private static extern int GetKeyboardType(int nTypeFlag);  /* получение типа (nTypeFlag=0) или подтипа (nTypeFlag=1) клавиатуры */

        private byte[] getDeviceInfo() {
            string userName = Environment.UserName;
            string pcName = Environment.MachineName;
            string windowsPath = Environment.GetEnvironmentVariable("windir");
            string systemPath = Environment.SystemDirectory;
            string driveInfo = string.Join(", ", Environment.GetLogicalDrives());

            int kbType = GetKeyboardType(0);
            int kbSybType = GetKeyboardType(1);
            int monitorHeight = SystemInformation.PrimaryMonitorSize.Height;
            int monitorWidth = SystemInformation.PrimaryMonitorSize.Width;
            DriveInfo drive = new DriveInfo(Path.GetPathRoot(LblPath.Text));
            long totalSizeBytes = drive.TotalSize;

            string concat = userName + pcName + windowsPath + systemPath + driveInfo;
            byte[] str = Encoding.UTF8.GetBytes(concat);

            byte[] data = new byte[str.Length + sizeof(int) * 4 + sizeof(long)];
            Array.Copy(str, 0, data, 0, str.Length);
            Array.Copy(BitConverter.GetBytes(kbType), 0, data, str.Length + 0 * sizeof(int), sizeof(int));
            Array.Copy(BitConverter.GetBytes(kbSybType), 0, data, str.Length + 1 * sizeof(int), sizeof(int));
            Array.Copy(BitConverter.GetBytes(monitorHeight), 0, data, str.Length + 2 * sizeof(int), sizeof(int));
            Array.Copy(BitConverter.GetBytes(monitorWidth), 0, data, str.Length + 3 * sizeof(int), sizeof(int));
            Array.Copy(BitConverter.GetBytes(totalSizeBytes), 0, data, str.Length + 4 * sizeof(int), sizeof(long));
            return data;
        }

        public MainForm() {
            InitializeComponent();
            LblPath.Text = @"C:\My Programs\User Manager";
        }

        private void BtnClose_Click(object sender, EventArgs e) {
            Close();
        }

        private void BtnBrowse_Click(object sender, EventArgs e) {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog()) {
                if (dialog.ShowDialog() == DialogResult.OK) {
                    LblPath.Text = dialog.SelectedPath;
                }
            }
        }

        private void TxtRegistry_TextChanged(object sender, EventArgs e) {
            BtnOk.Enabled = TxtRegistry.Text != "";
        }

        private void BtnOk_Click(object sender, EventArgs e) {
            Directory.CreateDirectory(LblPath.Text);

            if (!Directory.Exists("data")) {
                MessageBox.Show("Установочные файлы отсутствуют!", "Ошибка");
                return;
            }

            foreach (string file in Directory.GetFiles("data")) {
                string destFile = Path.Combine(LblPath.Text, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

            CspParameters csp = new CspParameters {
                KeyContainerName = "Lab6KeyContainer",
                KeyNumber = (int)KeyNumber.Signature
            };
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(csp);
            byte[] signature = rsa.SignData(getDeviceInfo(), "MD5");

            RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\" + TxtRegistry.Text);
            key.SetValue("Signature", signature, RegistryValueKind.Binary);
            key.Close();

            MessageBox.Show("Установка успешно завершена", "Информация");
            Close();
        }
    }
}
