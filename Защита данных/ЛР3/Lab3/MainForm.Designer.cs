namespace Lab1 {
    partial class MainForm {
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.hgfjToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuNewUser = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuPassChange = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuClose = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuDestroy = new System.Windows.Forms.ToolStripMenuItem();
            this.dasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.BtnSave = new System.Windows.Forms.Button();
            this.BtnExit = new System.Windows.Forms.Button();
            this.BtnReset = new System.Windows.Forms.Button();
            this.DG = new System.Windows.Forms.DataGridView();
            this.UserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Blocked = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.PassRestricted = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.PassReset = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.BtnDelUser = new System.Windows.Forms.Button();
            this.BtnAddUser = new System.Windows.Forms.Button();
            this.BtnDestroy = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hgfjToolStripMenuItem,
            this.dasToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(10, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(753, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // hgfjToolStripMenuItem
            // 
            this.hgfjToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuNewUser,
            this.MenuPassChange,
            this.MenuClose,
            this.MenuDestroy});
            this.hgfjToolStripMenuItem.Name = "hgfjToolStripMenuItem";
            this.hgfjToolStripMenuItem.Size = new System.Drawing.Size(65, 24);
            this.hgfjToolStripMenuItem.Text = "Меню";
            // 
            // MenuNewUser
            // 
            this.MenuNewUser.Name = "MenuNewUser";
            this.MenuNewUser.Size = new System.Drawing.Size(247, 26);
            this.MenuNewUser.Text = "Создать пользователя";
            this.MenuNewUser.Click += new System.EventHandler(this.NewUser_Click);
            // 
            // MenuPassChange
            // 
            this.MenuPassChange.Name = "MenuPassChange";
            this.MenuPassChange.Size = new System.Drawing.Size(247, 26);
            this.MenuPassChange.Text = "Сменить пароль";
            this.MenuPassChange.Click += new System.EventHandler(this.MenuPassChange_Click);
            // 
            // MenuClose
            // 
            this.MenuClose.Name = "MenuClose";
            this.MenuClose.Size = new System.Drawing.Size(247, 26);
            this.MenuClose.Text = "Выйти";
            this.MenuClose.Click += new System.EventHandler(this.Close_Click);
            // 
            // MenuDestroy
            // 
            this.MenuDestroy.Name = "MenuDestroy";
            this.MenuDestroy.Size = new System.Drawing.Size(247, 26);
            this.MenuDestroy.Text = "Закрыть программу";
            this.MenuDestroy.Click += new System.EventHandler(this.Destroy_Click);
            // 
            // dasToolStripMenuItem
            // 
            this.dasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuAbout});
            this.dasToolStripMenuItem.Name = "dasToolStripMenuItem";
            this.dasToolStripMenuItem.Size = new System.Drawing.Size(81, 24);
            this.dasToolStripMenuItem.Text = "Справка";
            // 
            // MenuAbout
            // 
            this.MenuAbout.Name = "MenuAbout";
            this.MenuAbout.Size = new System.Drawing.Size(187, 26);
            this.MenuAbout.Text = "О программе";
            this.MenuAbout.Click += new System.EventHandler(this.MenuAbout_Click);
            // 
            // BtnSave
            // 
            this.BtnSave.Location = new System.Drawing.Point(12, 468);
            this.BtnSave.Margin = new System.Windows.Forms.Padding(4);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Size = new System.Drawing.Size(219, 29);
            this.BtnSave.TabIndex = 3;
            this.BtnSave.Text = "Сохранить изменения";
            this.BtnSave.UseVisualStyleBackColor = true;
            this.BtnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // BtnExit
            // 
            this.BtnExit.Location = new System.Drawing.Point(522, 431);
            this.BtnExit.Margin = new System.Windows.Forms.Padding(4);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(219, 29);
            this.BtnExit.TabIndex = 4;
            this.BtnExit.Text = "Выйти из аккаунта";
            this.BtnExit.UseVisualStyleBackColor = true;
            this.BtnExit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // BtnReset
            // 
            this.BtnReset.Location = new System.Drawing.Point(267, 468);
            this.BtnReset.Margin = new System.Windows.Forms.Padding(4);
            this.BtnReset.Name = "BtnReset";
            this.BtnReset.Size = new System.Drawing.Size(219, 29);
            this.BtnReset.TabIndex = 5;
            this.BtnReset.Text = "Сбросить изменения";
            this.BtnReset.UseVisualStyleBackColor = true;
            this.BtnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // DG
            // 
            this.DG.AllowUserToAddRows = false;
            this.DG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DG.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.UserName,
            this.Blocked,
            this.PassRestricted,
            this.PassReset});
            this.DG.Location = new System.Drawing.Point(12, 31);
            this.DG.Name = "DG";
            this.DG.RowHeadersWidth = 51;
            this.DG.RowTemplate.Height = 24;
            this.DG.Size = new System.Drawing.Size(729, 381);
            this.DG.TabIndex = 1;
            this.DG.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellDoubleClick);
            this.DG.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DG_CellMouseUp);
            this.DG.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.DG_CellValueChanged);
            // 
            // UserName
            // 
            this.UserName.HeaderText = "Имя";
            this.UserName.MaxInputLength = 128;
            this.UserName.MinimumWidth = 6;
            this.UserName.Name = "Name";
            this.UserName.ReadOnly = true;
            this.UserName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.UserName.Width = 300;
            // 
            // Blocked
            // 
            this.Blocked.HeaderText = "Блокировка";
            this.Blocked.MinimumWidth = 6;
            this.Blocked.Name = "Blocked";
            this.Blocked.Width = 125;
            // 
            // PassRestricted
            // 
            this.PassRestricted.HeaderText = "Ограничения на пароль";
            this.PassRestricted.MinimumWidth = 6;
            this.PassRestricted.Name = "PassRestrictions";
            this.PassRestricted.Width = 125;
            // 
            // PassReset
            // 
            this.PassReset.HeaderText = "Сброс пароля";
            this.PassReset.MinimumWidth = 6;
            this.PassReset.Name = "PassNeedChange";
            this.PassReset.Width = 125;
            // 
            // BtnDelete
            // 
            this.BtnDelUser.Location = new System.Drawing.Point(267, 431);
            this.BtnDelUser.Margin = new System.Windows.Forms.Padding(4);
            this.BtnDelUser.Name = "BtnDelete";
            this.BtnDelUser.Size = new System.Drawing.Size(219, 29);
            this.BtnDelUser.TabIndex = 6;
            this.BtnDelUser.Text = "Удалить пользователя";
            this.BtnDelUser.UseVisualStyleBackColor = true;
            this.BtnDelUser.Click += new System.EventHandler(this.BtnDelUser_Click);
            // 
            // BtnUserAdd
            // 
            this.BtnAddUser.Location = new System.Drawing.Point(13, 431);
            this.BtnAddUser.Margin = new System.Windows.Forms.Padding(4);
            this.BtnAddUser.Name = "BtnUserAdd";
            this.BtnAddUser.Size = new System.Drawing.Size(219, 29);
            this.BtnAddUser.TabIndex = 7;
            this.BtnAddUser.Text = "Создать пользователя";
            this.BtnAddUser.UseVisualStyleBackColor = true;
            this.BtnAddUser.Click += new System.EventHandler(this.NewUser_Click);
            // 
            // BtnDestroy
            // 
            this.BtnDestroy.Location = new System.Drawing.Point(522, 468);
            this.BtnDestroy.Margin = new System.Windows.Forms.Padding(4);
            this.BtnDestroy.Name = "BtnDestroy";
            this.BtnDestroy.Size = new System.Drawing.Size(219, 29);
            this.BtnDestroy.TabIndex = 8;
            this.BtnDestroy.Text = "Закрыть программу";
            this.BtnDestroy.UseVisualStyleBackColor = true;
            this.BtnDestroy.Click += new System.EventHandler(this.Destroy_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(753, 507);
            this.Controls.Add(this.BtnDestroy);
            this.Controls.Add(this.BtnAddUser);
            this.Controls.Add(this.BtnDelUser);
            this.Controls.Add(this.BtnReset);
            this.Controls.Add(this.BtnExit);
            this.Controls.Add(this.BtnSave);
            this.Controls.Add(this.DG);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "Панель управления";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DG)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuAbout;
        private System.Windows.Forms.ToolStripMenuItem hgfjToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuPassChange;
        private System.Windows.Forms.ToolStripMenuItem MenuClose;
        private System.Windows.Forms.ToolStripMenuItem MenuDestroy;
        private System.Windows.Forms.Button BtnSave;
        private System.Windows.Forms.Button BtnExit;
        private System.Windows.Forms.Button BtnReset;
        private System.Windows.Forms.ToolStripMenuItem MenuNewUser;
        private System.Windows.Forms.DataGridView DG;
        private System.Windows.Forms.Button BtnDelUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn UserName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Blocked;
        private System.Windows.Forms.DataGridViewCheckBoxColumn PassRestricted;
        private System.Windows.Forms.DataGridViewCheckBoxColumn PassReset;
        private System.Windows.Forms.Button BtnAddUser;
        private System.Windows.Forms.Button BtnDestroy;
    }
}