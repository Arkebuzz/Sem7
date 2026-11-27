using Microsoft.Win32;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Lab1 {
    public partial class UnlockForm : Form {
        string fileName;
        bool firstRun;
        public CryptoDB db;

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
            DriveInfo drive = new DriveInfo(Application.StartupPath);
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

        public UnlockForm(string fileName) {
            this.fileName = fileName;
            this.firstRun = !File.Exists(fileName);

            InitializeComponent();
            
            if (firstRun) {
                LblPassRepeat.Visible = true;
                InpPassRepeat.Visible = true;
            }
        }

        private void BtnOk_Click(object sender, EventArgs e) {
            RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\" + InpRegistry.Text);
            if (key == null) {
                InpRegistry.Text = "";
                MessageBox.Show("Не удалось найти раздел реестра с таким названием!", "Ошибка");
                return;
            }
            var value = key.GetValue("Signature");
            if (value == null) {
                InpRegistry.Text = "";
                MessageBox.Show("Не удалось найти параметр реестра!", "Ошибка");
                return;
            }

            byte[] signature = value as byte[];

            CspParameters csp = new CspParameters {
                KeyContainerName = "Lab6KeyContainer",
                KeyNumber = (int)KeyNumber.Signature
            };
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(csp);
            if (!rsa.VerifyData(getDeviceInfo(), "MD5", signature)) {
                MessageBox.Show("У вас нет права использования данной программы!", "Ошибка");
                Close();
                return;
            }

            if (firstRun) {
                if (InpPass.Text != InpPassRepeat.Text) {
                    InpPass.Text = "";
                    InpPassRepeat.Text = "";
                    MessageBox.Show("Парольные фразы не совпадают!", "Ошибка");
                } else if (InpPass.Text.Length == 0) {
                    MessageBox.Show("Парольная фраза не может быть пустой!", "Ошибка");
                } else {
                    db = new CryptoDB(fileName, CryptoDB.GetHash(InpPass.Text));
                    DialogResult = DialogResult.OK;
                    Close();
                }
            } else {
                try {
                    db = new CryptoDB(fileName, CryptoDB.GetHash(InpPass.Text));
                    DialogResult = DialogResult.OK;
                }
                catch (ArgumentException) {
                    InpPass.Text = "";
                    MessageBox.Show("Неверная парольная фраза!", "Ошибка");
                }
                Close();
            }
        }

        private void BtnClose_Click(object sender, EventArgs e) {
            Close();
        }
    }
}
