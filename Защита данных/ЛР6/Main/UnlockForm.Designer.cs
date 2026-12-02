namespace Lab1 {
    partial class UnlockForm {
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
            this.LblPass = new System.Windows.Forms.Label();
            this.InpPass = new System.Windows.Forms.TextBox();
            this.LblPassRepeat = new System.Windows.Forms.Label();
            this.InpPassRepeat = new System.Windows.Forms.TextBox();
            this.BtnOk = new System.Windows.Forms.Button();
            this.BtnClose = new System.Windows.Forms.Button();
            this.InpRegistry = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // LblPass
            // 
            this.LblPass.AutoSize = true;
            this.LblPass.Location = new System.Drawing.Point(15, 55);
            this.LblPass.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblPass.Name = "LblPass";
            this.LblPass.Size = new System.Drawing.Size(172, 24);
            this.LblPass.TabIndex = 5;
            this.LblPass.Text = "Парольная фраза:";
            // 
            // InpPass
            // 
            this.InpPass.Location = new System.Drawing.Point(202, 52);
            this.InpPass.Margin = new System.Windows.Forms.Padding(4);
            this.InpPass.Name = "InpPass";
            this.InpPass.PasswordChar = '*';
            this.InpPass.Size = new System.Drawing.Size(187, 29);
            this.InpPass.TabIndex = 10;
            this.InpPass.UseSystemPasswordChar = true;
            // 
            // LblPassRepeat
            // 
            this.LblPassRepeat.AutoSize = true;
            this.LblPassRepeat.Location = new System.Drawing.Point(15, 91);
            this.LblPassRepeat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblPassRepeat.Name = "LblPassRepeat";
            this.LblPassRepeat.Size = new System.Drawing.Size(173, 24);
            this.LblPassRepeat.TabIndex = 11;
            this.LblPassRepeat.Text = "Повторите фразу:";
            this.LblPassRepeat.Visible = false;
            // 
            // InpPassRepeat
            // 
            this.InpPassRepeat.Location = new System.Drawing.Point(202, 88);
            this.InpPassRepeat.Margin = new System.Windows.Forms.Padding(4);
            this.InpPassRepeat.Name = "InpPassRepeat";
            this.InpPassRepeat.PasswordChar = '*';
            this.InpPassRepeat.Size = new System.Drawing.Size(187, 29);
            this.InpPassRepeat.TabIndex = 12;
            this.InpPassRepeat.UseSystemPasswordChar = true;
            this.InpPassRepeat.Visible = false;
            // 
            // BtnOk
            // 
            this.BtnOk.Location = new System.Drawing.Point(13, 128);
            this.BtnOk.Margin = new System.Windows.Forms.Padding(4);
            this.BtnOk.Name = "BtnOk";
            this.BtnOk.Size = new System.Drawing.Size(130, 29);
            this.BtnOk.TabIndex = 13;
            this.BtnOk.Text = "Ок";
            this.BtnOk.UseVisualStyleBackColor = true;
            this.BtnOk.Click += new System.EventHandler(this.BtnOk_Click);
            // 
            // BtnClose
            // 
            this.BtnClose.Location = new System.Drawing.Point(259, 128);
            this.BtnClose.Margin = new System.Windows.Forms.Padding(4);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(130, 29);
            this.BtnClose.TabIndex = 14;
            this.BtnClose.Text = "Отмена";
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // InpRegistry
            // 
            this.InpRegistry.Location = new System.Drawing.Point(202, 13);
            this.InpRegistry.Margin = new System.Windows.Forms.Padding(4);
            this.InpRegistry.Name = "InpRegistry";
            this.InpRegistry.Size = new System.Drawing.Size(187, 29);
            this.InpRegistry.TabIndex = 16;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 16);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 24);
            this.label1.TabIndex = 15;
            this.label1.Text = "Раздел реестра:";
            // 
            // UnlockForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(413, 170);
            this.Controls.Add(this.InpRegistry);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.BtnOk);
            this.Controls.Add(this.InpPassRepeat);
            this.Controls.Add(this.LblPassRepeat);
            this.Controls.Add(this.InpPass);
            this.Controls.Add(this.LblPass);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UnlockForm";
            this.Text = "Запуск программы";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblPass;
        private System.Windows.Forms.TextBox InpPass;
        private System.Windows.Forms.Label LblPassRepeat;
        private System.Windows.Forms.TextBox InpPassRepeat;
        private System.Windows.Forms.Button BtnOk;
        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.TextBox InpRegistry;
        private System.Windows.Forms.Label label1;
    }
}