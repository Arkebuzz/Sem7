using System;
using System.Windows.Forms;

namespace Lab1 {
    public partial class ChangePasswordForm : Form {
        public bool isPassChanged = false;
        int userID;
        DB db;
        FormLogin formLogin;

        public ChangePasswordForm(DB db, FormLogin formLogin, int userID) {
            this.db = db;
            this.formLogin = formLogin;
            this.userID = userID;

            InitializeComponent();
            
            if (db.users[userID].Password == "") {
                LblPassOld.Hide();
                InpPassOld.Hide();
            }
        }

        private void BtnOk_Click(object sender, EventArgs e) {
            if (!InpPassNew.Text.Equals(InpPassRepeat.Text)) {
                InpPassNew.Text = "";
                InpPassRepeat.Text = "";
                MessageBox.Show("Пароли не совпадают!", "Ошибка");
                return;
            }

            int res = db.UpdateUserPassword(userID, InpPassOld.Text, InpPassNew.Text);
            if (res > 0) {
                isPassChanged = true;
                MessageBox.Show("Пароль успешно изменен!", "Информация");
                db.SaveDB();
                Close();
            } else if (res == DB.FIND_PASS_INVALID) {
                InpPassOld.Text = "";
                MessageBox.Show("Неверный пароль!", "Ошибка");
            } else if (res == DB.USER_PASS_RESTRICT) {
                InpPassNew.Text = "";
                InpPassRepeat.Text = "";
                MessageBox.Show("Новый пароль не соответствует ограничениям:\nДолжны быть латинские и кириллические символы!", "Ошибка");
            } else if (res == DB.USER_PASS_LENGTH) {
                MessageBox.Show("Пароль не может быть пустым!", "Ошибка");
            } else {
                MessageBox.Show("Непредвиденная ошибка!", "Ошибка");
            }
        }

        private void BtnClose_Click(object sender, EventArgs e) {
            Close();
        }

        private void ChangePasswordForm_FormClosing(object sender, FormClosingEventArgs e) {
            if (formLogin != null) {
                formLogin.Show();
            }
        }

        private void InpPassOld_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = true;
                InpPassNew.Focus();
            }
        }

        private void InpPassNew_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = true;
                InpPassRepeat.Focus();
            }
        }

        private void InpPassRepeat_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = true;
                BtnOk.Focus();
            }
        }
    }
}
