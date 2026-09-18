using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab1 {
    public partial class AddUserForm : Form {
        DB db;

        public AddUserForm(DB db) {
            this.db = db;
            InitializeComponent();
        }

        private void BtnOk_Click(object sender, EventArgs e) {
            User user = new User(
                InpLogin.Text,
                "",
                CBBlock.Checked,
                CBPassRestrict.Checked
            );
            int res = db.AddUser(user);
            if (res == DB.USER_SAVE) {
                Close();
            } else if (res == DB.USER_NAME_UNIQUE) {
                MessageBox.Show("Пользователь с таким именем уже существует!", "Ошибка");
            } else if (res == DB.USER_NAME_LENGTH) {
                MessageBox.Show("Имя пользователя не должно быть пустым, максимальная длина 128 символов!", "Ошибка");
            }
        }

        private void BtnClose_Click(object sender, EventArgs e) {
            Close();
        }

        private void InpLogin_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = true;
                BtnOk.Focus();
            }
        }
    }
}
