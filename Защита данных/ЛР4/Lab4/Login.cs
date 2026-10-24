using System;
using System.IO;
using System.Windows.Forms;

namespace Lab1 {
    public partial class FormLogin : Form {
        DB db;
        int invalidPassCounter;

        public FormLogin(DB db) {
            InitializeComponent();
            this.db = db;
            ResetForm();
        }

        private void ResetForm() {
            InpLogin.Text = "";
            InpPassword.Text = "";
            InpLogin.Focus();
            invalidPassCounter = 0;
        }

        private void BtnCancel_Click(object sender, EventArgs e) {
            Close();
        }

        private void BtnLogin_Click(object sender, EventArgs e) {
            int userID;
            int res = db.FindUser(InpLogin.Text.ToLower(), InpPassword.Text, out userID);

            if (res > 0) {
                Hide();
                ResetForm();

                if (db.users[userID].Blocked) {
                    MessageBox.Show("Вход заблокирован, обратитесь к администратору!", "Информация");
                    Show();
                } else if (db.users[userID].PassNeedChange) {
                    ChangePasswordForm changePasswordForm = new ChangePasswordForm(db, this, userID);
                    changePasswordForm.Show();
                } else if (!db.users[userID].IsPasswordCorrect()) { 
                    DialogResult resMB = MessageBox.Show(
                        "Ваш пароль не соответствует установленным ограничениям.\nИзменить его?", 
                        "Внимание", MessageBoxButtons.YesNo
                    );

                    if (resMB == DialogResult.Yes) {
                        ChangePasswordForm changePasswordForm = new ChangePasswordForm(db, this, userID);
                        changePasswordForm.Show();
                    } else {
                        MainForm mainForm = new MainForm(db, this, userID, res == DB.FIND_ADMIN);
                        mainForm.Show();
                    }
                } 
                else {
                    MainForm mainForm = new MainForm(db, this, userID, res == DB.FIND_ADMIN);
                    mainForm.Show();
                }
            } else {
                InpPassword.Text = "";

                if (res == DB.FIND_NAME_INVALID) {
                    MessageBox.Show("Пользователь с таким именем не найден!", "Ошибка");
                } else {
                    invalidPassCounter++;
                    if (invalidPassCounter > 2) {
                        MessageBox.Show("Вы ввели неверный пароль 3 раза.\nЗавершение работы программы...", "Ошибка");
                        Close();
                    } else {
                        MessageBox.Show(
                            "Вы ввели неверный пароль " + invalidPassCounter + " раз.\n" +
                            "На 3 раз программа будет завершена.",
                            "Ошибка"
                        );
                    }
                }
            }
        }

        private void InpLogin_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = true;
                InpPassword.Focus();
            }
        }

        private void InpPassword_KeyPress(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = true;
                BtnLogin.Focus();
            }
        }

        private void FormLogin_FormClosing(object sender, FormClosingEventArgs e) {
            db.WriteDB();
        }
    }
}
