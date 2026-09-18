using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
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
