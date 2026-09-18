using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab1 {
    public partial class MainForm : Form {
        DB db;
        FormLogin formLogin;
        int userID;

        public MainForm(DB db, FormLogin formLogin, int userID, bool isAdmin) {
            this.db = db;
            this.formLogin = formLogin;
            this.userID = userID;

            InitializeComponent();

            DG.AutoGenerateColumns = false;
            UserName.DataPropertyName = "Name";
            Blocked.DataPropertyName = "Blocked";
            PassRestricted.DataPropertyName = "PassRestrictions";
            PassReset.DataPropertyName = "PassNeedChange";

            if (!isAdmin) {
                MenuNewUser.Visible = false;
                DG.Hide();
                BtnDelUser.Hide();
                BtnAddUser.Hide();
                BtnReset.Hide();
                BtnSave.Hide();
            } else {
                DG.DataBindingComplete += SetAdminReadOnly;
                DGReset();
            }
        }

        private void SetAdminReadOnly(object sender, DataGridViewBindingCompleteEventArgs e) {
            DG.Rows[0].Cells[1].ReadOnly = true;
            DG.Rows[0].Cells[3].ReadOnly = true;
        }

        private void DGReset(bool dbReload = false) {
            if (dbReload) {
                db.LoadDB();
            }
            DG.DataSource = null;
            DG.DataSource = db.users;
            DG.Refresh();
        }

        private void Exit_Click(object sender, EventArgs e) {
            Close();
        }

        private void NewUser_Click(object sender, EventArgs e) {
            AddUserForm addUserForm = new AddUserForm(db);
            addUserForm.ShowDialog();
            DGReset();
        }

        private void BtnReset_Click(object sender, EventArgs e) {
            DGReset(true);
        }

        private void BtnSave_Click(object sender, EventArgs e) {
            db.SaveDB();
            DGReset();
        }

        private void Close_Click(object sender, EventArgs e) {
            Close();
        }

        private void Destroy_Click(object sender, EventArgs e) {
            if (CheckYouSure()) {
                Application.Exit();
            }
        }

        private void BtnDelUser_Click(object sender, EventArgs e) {
            if (DG.CurrentCell.RowIndex < 0) return;
            if (DG.CurrentCell.RowIndex == 0) {
                MessageBox.Show("Невозможно удалить администратора!", "Ошибка");
                return;
            }
            db.users.RemoveAt(DG.CurrentCell.RowIndex);
            DGReset();
        }

        private void MenuPassChange_Click(object sender, EventArgs e) {
            if (!CheckYouSure()) return;

            ChangePasswordForm changePasswordForm = new ChangePasswordForm(db, null, userID);
            changePasswordForm.ShowDialog();
            if (changePasswordForm.isPassChanged) {
                Close();
            }
        }

        private void MenuAbout_Click(object sender, EventArgs e) {
            AboutForm about = new AboutForm();
            about.Show();
        }

        private bool CheckYouSure() {
            if (userID == 0 && db.isChanged) {
                DialogResult res = MessageBox.Show(
                    "БД была изменена.\nСохранить изменения?",
                    "Информация",
                    MessageBoxButtons.YesNoCancel
                );

                if (res == DialogResult.Yes) {
                    db.SaveDB();
                } else if (res == DialogResult.No) {
                    DGReset(true);
                } else {
                    return false;
                }
            } else if (db.isChanged) {
                db.SaveDB();
            }
            return true;
        }

        private void DG_CellValueChanged(object sender, DataGridViewCellEventArgs e) {
            int col = e.ColumnIndex;
            int row = e.RowIndex;

            if (col > 0 && row != -1) {
                if (col == 3 && !(bool)DG[col, row].Value) {
                    DG.CellValueChanged -= DG_CellValueChanged;
                    DG[col, row].Value = true;
                    DG.CellValueChanged += DG_CellValueChanged;
                    return;
                }
                db.isChanged = true;
            }
        }

        private void DG_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e) {
            if (e.ColumnIndex > 0 && e.RowIndex != -1) {
                DG.EndEdit();
            }
        }

        private void DG_CellDoubleClick(object sender, DataGridViewCellEventArgs e) {
            if (e.ColumnIndex > 0 && e.RowIndex != -1) {
                DG.EndEdit();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e) {
            if (CheckYouSure()) {
                formLogin.Show();
            } else {
                e.Cancel = true;
            }
        }
    }
}
