using System;
using System.IO;
using System.Windows.Forms;

namespace Lab1 {
    public partial class UnlockForm : Form {
        string fileName;
        bool firstRun;
        public CryptoDB db;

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
                catch (ArgumentException _) {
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
