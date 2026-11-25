using System;
using System.Windows.Forms;
using Npgsql;

namespace KR_BD {
    public partial class LoginForm : Form {
        public string Password { get; private set; }

        public LoginForm() {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, EventArgs e) {
            try {
                using (var connection = new NpgsqlConnection(DB.ConnectionString(passwordBox.Text))) {
                    connection.Open();
                }
            } catch (Exception) {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error
                );
                return;
            }

            Password = passwordBox.Text;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
