namespace Lab1 {
    partial class ChangePasswordForm {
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
            this.LblPassOld = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.InpPassOld = new System.Windows.Forms.TextBox();
            this.InpPassNew = new System.Windows.Forms.TextBox();
            this.InpPassRepeat = new System.Windows.Forms.TextBox();
            this.BtnOk = new System.Windows.Forms.Button();
            this.BtnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LblPassOld
            // 
            this.LblPassOld.AutoSize = true;
            this.LblPassOld.Location = new System.Drawing.Point(12, 12);
            this.LblPassOld.Name = "LblPassOld";
            this.LblPassOld.Size = new System.Drawing.Size(143, 20);
            this.LblPassOld.TabIndex = 5;
            this.LblPassOld.Text = "Старый пароль:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Новый пароль:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "Повторите пароль:";
            // 
            // InpPassOld
            // 
            this.InpPassOld.Location = new System.Drawing.Point(210, 6);
            this.InpPassOld.Margin = new System.Windows.Forms.Padding(4);
            this.InpPassOld.Name = "InpPassOld";
            this.InpPassOld.PasswordChar = '*';
            this.InpPassOld.Size = new System.Drawing.Size(167, 26);
            this.InpPassOld.TabIndex = 8;
            this.InpPassOld.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.InpPassOld_KeyPress);
            // 
            // InpPassNew
            // 
            this.InpPassNew.Location = new System.Drawing.Point(210, 40);
            this.InpPassNew.Margin = new System.Windows.Forms.Padding(4);
            this.InpPassNew.Name = "InpPassNew";
            this.InpPassNew.PasswordChar = '*';
            this.InpPassNew.Size = new System.Drawing.Size(167, 26);
            this.InpPassNew.TabIndex = 9;
            this.InpPassNew.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.InpPassNew_KeyPress);
            // 
            // InpPassRepeat
            // 
            this.InpPassRepeat.Location = new System.Drawing.Point(210, 74);
            this.InpPassRepeat.Margin = new System.Windows.Forms.Padding(4);
            this.InpPassRepeat.Name = "InpPassRepeat";
            this.InpPassRepeat.PasswordChar = '*';
            this.InpPassRepeat.Size = new System.Drawing.Size(167, 26);
            this.InpPassRepeat.TabIndex = 10;
            this.InpPassRepeat.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.InpPassRepeat_KeyPress);
            // 
            // BtnOk
            // 
            this.BtnOk.Location = new System.Drawing.Point(16, 129);
            this.BtnOk.Margin = new System.Windows.Forms.Padding(4);
            this.BtnOk.Name = "BtnOk";
            this.BtnOk.Size = new System.Drawing.Size(130, 29);
            this.BtnOk.TabIndex = 11;
            this.BtnOk.Text = "Ок";
            this.BtnOk.UseVisualStyleBackColor = true;
            this.BtnOk.Click += new System.EventHandler(this.BtnOk_Click);
            // 
            // BtnClose
            // 
            this.BtnClose.Location = new System.Drawing.Point(247, 129);
            this.BtnClose.Margin = new System.Windows.Forms.Padding(4);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(130, 29);
            this.BtnClose.TabIndex = 12;
            this.BtnClose.Text = "Отмена";
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // ChangePasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 167);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.BtnOk);
            this.Controls.Add(this.InpPassRepeat);
            this.Controls.Add(this.InpPassNew);
            this.Controls.Add(this.InpPassOld);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LblPassOld);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ChangePasswordForm";
            this.Text = "Смена пароля";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ChangePasswordForm_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblPassOld;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox InpPassOld;
        private System.Windows.Forms.TextBox InpPassNew;
        private System.Windows.Forms.TextBox InpPassRepeat;
        private System.Windows.Forms.Button BtnOk;
        private System.Windows.Forms.Button BtnClose;
    }
}