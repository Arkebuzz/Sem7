using System;
using System.Windows.Forms;

namespace KR_DataHiding {
    public partial class MainForm : Form {
        public MainForm() {
            InitializeComponent();
        }

        private void MenuClose_Click(object sender, EventArgs e) {
            Close();
        }

        private void MenuAbout_Click(object sender, EventArgs e) {
            AboutForm aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }
    }
}
