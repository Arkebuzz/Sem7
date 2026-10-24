namespace Lab1 {
    partial class AddUserForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.UserName = new System.Windows.Forms.Label();
            this.InpLogin = new System.Windows.Forms.TextBox();
            this.BtnOk = new System.Windows.Forms.Button();
            this.BtnClose = new System.Windows.Forms.Button();
            this.CBPassRestrict = new System.Windows.Forms.CheckBox();
            this.CBBlock = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // UserName
            // 
            this.UserName.AutoSize = true;
            this.UserName.Location = new System.Drawing.Point(12, 19);
            this.UserName.Name = "UserName";
            this.UserName.Size = new System.Drawing.Size(135, 17);
            this.UserName.TabIndex = 5;
            this.UserName.Text = "Имя пользователя:";
            // 
            // InpLogin
            // 
            this.InpLogin.Location = new System.Drawing.Point(206, 13);
            this.InpLogin.Margin = new System.Windows.Forms.Padding(4);
            this.InpLogin.Name = "InpLogin";
            this.InpLogin.Size = new System.Drawing.Size(167, 23);
            this.InpLogin.TabIndex = 6;
            this.InpLogin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.InpLogin_KeyPress);
            // 
            // BtnOk
            // 
            this.BtnOk.Location = new System.Drawing.Point(16, 130);
            this.BtnOk.Margin = new System.Windows.Forms.Padding(4);
            this.BtnOk.Name = "BtnOk";
            this.BtnOk.Size = new System.Drawing.Size(94, 29);
            this.BtnOk.TabIndex = 7;
            this.BtnOk.Text = "Ок";
            this.BtnOk.UseVisualStyleBackColor = true;
            this.BtnOk.Click += new System.EventHandler(this.BtnOk_Click);
            // 
            // BtnClose
            // 
            this.BtnClose.Location = new System.Drawing.Point(279, 130);
            this.BtnClose.Margin = new System.Windows.Forms.Padding(4);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(94, 29);
            this.BtnClose.TabIndex = 8;
            this.BtnClose.Text = "Отмена";
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // CBPassRestrict
            // 
            this.CBPassRestrict.AutoSize = true;
            this.CBPassRestrict.Checked = true;
            this.CBPassRestrict.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CBPassRestrict.Location = new System.Drawing.Point(95, 58);
            this.CBPassRestrict.Name = "CBPassRestrict";
            this.CBPassRestrict.Size = new System.Drawing.Size(186, 21);
            this.CBPassRestrict.TabIndex = 11;
            this.CBPassRestrict.Text = "Ограничения на пароль";
            this.CBPassRestrict.UseVisualStyleBackColor = true;
            // 
            // CBBlock
            // 
            this.CBBlock.AutoSize = true;
            this.CBBlock.Location = new System.Drawing.Point(95, 88);
            this.CBBlock.Name = "CBBlock";
            this.CBBlock.Size = new System.Drawing.Size(145, 21);
            this.CBBlock.TabIndex = 12;
            this.CBBlock.Text = "Блокировать вход";
            this.CBBlock.UseVisualStyleBackColor = true;
            // 
            // AddUserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(387, 170);
            this.Controls.Add(this.CBBlock);
            this.Controls.Add(this.CBPassRestrict);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.BtnOk);
            this.Controls.Add(this.InpLogin);
            this.Controls.Add(this.UserName);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AddUserForm";
            this.Text = "Создание пользователя";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label UserName;
        private System.Windows.Forms.TextBox InpLogin;
        private System.Windows.Forms.Button BtnOk;
        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.CheckBox CBPassRestrict;
        private System.Windows.Forms.CheckBox CBBlock;
    }
}