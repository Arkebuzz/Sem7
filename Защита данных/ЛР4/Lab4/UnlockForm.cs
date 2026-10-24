using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab1 {
    public partial class UnlockForm : Form {
        string fileName;
        bool firstRun;
        public DB db;

        public UnlockForm(string fileName) {
            this.fileName = fileName;
            this.firstRun = !File.Exists(fileName);

            InitializeComponent();
            
            if (firstRun) {
                LblPassRepeat.Visible = true;
                InpPassRepeat.Visible = true;
            }
        }

        private byte[] GetHash() {
            MD2Digest md2 = new MD2Digest();

            byte[] bytePass = Encoding.Unicode.GetBytes(InpPass.Text);
            md2.BlockUpdate(bytePass, 0, bytePass.Length);

            byte[] hash = new byte[md2.GetDigestSize()];
            md2.DoFinal(hash, 0);

            return hash;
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
                    db = new DB(fileName, GetHash());
                    DialogResult = DialogResult.OK;
                    Close();
                }
            } else {
                byte[] hash = GetHash();

                RC4Engine rc4 = new RC4Engine();
                rc4.Init(false, new KeyParameter(hash));

                byte[] crypto = File.ReadAllBytes(fileName);
                byte[] data = new byte[crypto.Length];

                rc4.ProcessBytes(crypto, 0, crypto.Length, data, 0);

                int size = "admin".Length * 2;
                byte[] name = new byte[size];
                Array.Copy(data, 5, name, 0, size);

                if (Encoding.Unicode.GetString(name) != "admin") {
                    InpPass.Text = "";
                    MessageBox.Show("Неверная парольная фраза!", "Ошибка");
                    return;
                }

                MemoryStream memory = new MemoryStream();
                memory.Write(data, 0, data.Length);

                db = new DB(fileName, GetHash(), memory);
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void BtnClose_Click(object sender, EventArgs e) {
            Close();
        }
    }
}
