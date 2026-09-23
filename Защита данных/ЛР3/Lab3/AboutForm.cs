using System;
using System.Windows.Forms;

namespace Lab1 {
    partial class AboutForm : Form {
        public AboutForm() {
            InitializeComponent();
        }

        private void okButton_Click(object sender, EventArgs e) {
            Close();
        }
    }
}
