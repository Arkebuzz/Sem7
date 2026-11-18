namespace KR_DataHiding {
    partial class MainForm {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent() {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuClose = new System.Windows.Forms.ToolStripMenuItem();
            this.справкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabFile = new System.Windows.Forms.TabPage();
            this.BtnBrowseUserFile = new System.Windows.Forms.Button();
            this.InputUserFile = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tabMessage = new System.Windows.Forms.TabPage();
            this.InputMessage = new System.Windows.Forms.TextBox();
            this.BtnBrowseContainer = new System.Windows.Forms.Button();
            this.InputContainer = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.InputPassRepeat = new System.Windows.Forms.TextBox();
            this.InputPassword = new System.Windows.Forms.TextBox();
            this.BtnInsert = new System.Windows.Forms.Button();
            this.BtnExtract = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.LblAvailableSize = new System.Windows.Forms.Label();
            this.ExtrToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.InsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.InfoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabFile.SuspendLayout();
            this.tabMessage.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.файлToolStripMenuItem,
            this.справкаToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(10, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(515, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.InsToolStripMenuItem,
            this.ExtrToolStripMenuItem,
            this.MenuClose});
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(59, 24);
            this.файлToolStripMenuItem.Text = "Файл";
            // 
            // MenuClose
            // 
            this.MenuClose.Name = "MenuClose";
            this.MenuClose.Size = new System.Drawing.Size(224, 26);
            this.MenuClose.Text = "Выход";
            this.MenuClose.Click += new System.EventHandler(this.MenuClose_Click);
            // 
            // справкаToolStripMenuItem
            // 
            this.справкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.InfoToolStripMenuItem1,
            this.MenuAbout});
            this.справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            this.справкаToolStripMenuItem.Size = new System.Drawing.Size(81, 24);
            this.справкаToolStripMenuItem.Text = "Справка";
            // 
            // MenuAbout
            // 
            this.MenuAbout.Name = "MenuAbout";
            this.MenuAbout.Size = new System.Drawing.Size(224, 26);
            this.MenuAbout.Text = "О программе";
            this.MenuAbout.Click += new System.EventHandler(this.MenuAbout_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabFile);
            this.tabControl1.Controls.Add(this.tabMessage);
            this.tabControl1.Location = new System.Drawing.Point(8, 36);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(470, 241);
            this.tabControl1.TabIndex = 17;
            // 
            // tabFile
            // 
            this.tabFile.Controls.Add(this.BtnBrowseUserFile);
            this.tabFile.Controls.Add(this.InputUserFile);
            this.tabFile.Controls.Add(this.label5);
            this.tabFile.Location = new System.Drawing.Point(4, 29);
            this.tabFile.Name = "tabFile";
            this.tabFile.Padding = new System.Windows.Forms.Padding(3);
            this.tabFile.Size = new System.Drawing.Size(462, 208);
            this.tabFile.TabIndex = 0;
            this.tabFile.Text = "Файл";
            this.tabFile.UseVisualStyleBackColor = true;
            // 
            // BtnBrowseUserFile
            // 
            this.BtnBrowseUserFile.Location = new System.Drawing.Point(365, 10);
            this.BtnBrowseUserFile.Name = "BtnBrowseUserFile";
            this.BtnBrowseUserFile.Size = new System.Drawing.Size(86, 29);
            this.BtnBrowseUserFile.TabIndex = 12;
            this.BtnBrowseUserFile.Text = "Обзор";
            this.BtnBrowseUserFile.UseVisualStyleBackColor = true;
            this.BtnBrowseUserFile.Click += new System.EventHandler(this.BtnBrowseUserFile_Click);
            // 
            // InputUserFile
            // 
            this.InputUserFile.Location = new System.Drawing.Point(11, 47);
            this.InputUserFile.Name = "InputUserFile";
            this.InputUserFile.Size = new System.Drawing.Size(440, 26);
            this.InputUserFile.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 14);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(149, 20);
            this.label5.TabIndex = 12;
            this.label5.Text = "Выберите файл:";
            // 
            // tabMessage
            // 
            this.tabMessage.Controls.Add(this.InputMessage);
            this.tabMessage.Location = new System.Drawing.Point(4, 29);
            this.tabMessage.Name = "tabMessage";
            this.tabMessage.Padding = new System.Windows.Forms.Padding(3);
            this.tabMessage.Size = new System.Drawing.Size(462, 208);
            this.tabMessage.TabIndex = 1;
            this.tabMessage.Text = "Сообщение";
            this.tabMessage.UseVisualStyleBackColor = true;
            // 
            // InputMessage
            // 
            this.InputMessage.Location = new System.Drawing.Point(7, 6);
            this.InputMessage.Multiline = true;
            this.InputMessage.Name = "InputMessage";
            this.InputMessage.Size = new System.Drawing.Size(449, 196);
            this.InputMessage.TabIndex = 0;
            // 
            // BtnBrowseContainer
            // 
            this.BtnBrowseContainer.Location = new System.Drawing.Point(409, 39);
            this.BtnBrowseContainer.Name = "BtnBrowseContainer";
            this.BtnBrowseContainer.Size = new System.Drawing.Size(86, 29);
            this.BtnBrowseContainer.TabIndex = 15;
            this.BtnBrowseContainer.Text = "Обзор";
            this.BtnBrowseContainer.UseVisualStyleBackColor = true;
            this.BtnBrowseContainer.Click += new System.EventHandler(this.BtnBrowseContainer_Click);
            // 
            // InputContainer
            // 
            this.InputContainer.Location = new System.Drawing.Point(25, 80);
            this.InputContainer.Name = "InputContainer";
            this.InputContainer.Size = new System.Drawing.Size(470, 26);
            this.InputContainer.TabIndex = 14;
            this.InputContainer.TextChanged += new System.EventHandler(this.InputContainer_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 43);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(155, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "Файл-контейнер:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.InputPassRepeat);
            this.groupBox1.Controls.Add(this.InputPassword);
            this.groupBox1.Location = new System.Drawing.Point(17, 165);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(485, 107);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Шифрование";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 36);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(153, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Введите пароль:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 65);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(196, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Подтвердите пароль:";
            // 
            // InputPassRepeat
            // 
            this.InputPassRepeat.Location = new System.Drawing.Point(242, 62);
            this.InputPassRepeat.Name = "InputPassRepeat";
            this.InputPassRepeat.Size = new System.Drawing.Size(204, 26);
            this.InputPassRepeat.TabIndex = 8;
            this.InputPassRepeat.UseSystemPasswordChar = true;
            // 
            // InputPassword
            // 
            this.InputPassword.Location = new System.Drawing.Point(242, 30);
            this.InputPassword.Name = "InputPassword";
            this.InputPassword.Size = new System.Drawing.Size(204, 26);
            this.InputPassword.TabIndex = 7;
            this.InputPassword.UseSystemPasswordChar = true;
            // 
            // BtnInsert
            // 
            this.BtnInsert.Location = new System.Drawing.Point(17, 596);
            this.BtnInsert.Name = "BtnInsert";
            this.BtnInsert.Size = new System.Drawing.Size(132, 29);
            this.BtnInsert.TabIndex = 13;
            this.BtnInsert.Text = "Встроить";
            this.BtnInsert.UseVisualStyleBackColor = true;
            this.BtnInsert.Click += new System.EventHandler(this.BtnInsert_Click);
            // 
            // BtnExtract
            // 
            this.BtnExtract.Location = new System.Drawing.Point(363, 596);
            this.BtnExtract.Name = "BtnExtract";
            this.BtnExtract.Size = new System.Drawing.Size(132, 29);
            this.BtnExtract.TabIndex = 19;
            this.BtnExtract.Text = "Извлечь";
            this.BtnExtract.UseVisualStyleBackColor = true;
            this.BtnExtract.Click += new System.EventHandler(this.BtnExtract_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tabControl1);
            this.groupBox2.Location = new System.Drawing.Point(17, 289);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(485, 286);
            this.groupBox2.TabIndex = 20;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Встраиваемая информация:";
            // 
            // LblAvailableSize
            // 
            this.LblAvailableSize.AutoSize = true;
            this.LblAvailableSize.Location = new System.Drawing.Point(22, 119);
            this.LblAvailableSize.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblAvailableSize.Name = "LblAvailableSize";
            this.LblAvailableSize.Size = new System.Drawing.Size(175, 20);
            this.LblAvailableSize.TabIndex = 21;
            this.LblAvailableSize.Text = "Доступный объем: -";
            // 
            // ExtrToolStripMenuItem
            // 
            this.ExtrToolStripMenuItem.Name = "ExtrToolStripMenuItem";
            this.ExtrToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.ExtrToolStripMenuItem.Text = "Извлечь";
            this.ExtrToolStripMenuItem.Click += new System.EventHandler(this.BtnExtract_Click);
            // 
            // InsToolStripMenuItem
            // 
            this.InsToolStripMenuItem.Name = "InsToolStripMenuItem";
            this.InsToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.InsToolStripMenuItem.Text = "Встроить";
            this.InsToolStripMenuItem.Click += new System.EventHandler(this.BtnInsert_Click);
            // 
            // InfoToolStripMenuItem1
            // 
            this.InfoToolStripMenuItem1.Name = "InfoToolStripMenuItem1";
            this.InfoToolStripMenuItem1.Size = new System.Drawing.Size(224, 26);
            this.InfoToolStripMenuItem1.Text = "Справка";
            this.InfoToolStripMenuItem1.Click += new System.EventHandler(this.InfoToolStripMenuItem1_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(515, 637);
            this.Controls.Add(this.LblAvailableSize);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.BtnExtract);
            this.Controls.Add(this.BtnInsert);
            this.Controls.Add(this.BtnBrowseContainer);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.InputContainer);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "MainForm";
            this.Text = "Стеганография аудио";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabFile.ResumeLayout(false);
            this.tabFile.PerformLayout();
            this.tabMessage.ResumeLayout(false);
            this.tabMessage.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuClose;
        private System.Windows.Forms.ToolStripMenuItem справкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuAbout;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox InputPassRepeat;
        private System.Windows.Forms.TextBox InputPassword;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabFile;
        private System.Windows.Forms.Button BtnBrowseUserFile;
        private System.Windows.Forms.TextBox InputUserFile;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TabPage tabMessage;
        private System.Windows.Forms.TextBox InputMessage;
        private System.Windows.Forms.Button BtnBrowseContainer;
        private System.Windows.Forms.TextBox InputContainer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnInsert;
        private System.Windows.Forms.Button BtnExtract;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label LblAvailableSize;
        private System.Windows.Forms.ToolStripMenuItem InsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ExtrToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem InfoToolStripMenuItem1;
    }
}

