namespace BTLLTTQ.Forms
{
    partial class CaiDat
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblName = new Label();
            lblRole = new Label();
            btnChangePass = new Button();
            btnLogout = new Button();
            btnExit = new Button();
            panelHeader = new Panel();
            panelFooter = new Panel();
            panelMain = new Panel();
            btnRestore = new Button();
            btnTheme = new Button();
            btnBackup = new Button();
            panelHeader.SuspendLayout();
            panelFooter.SuspendLayout();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.Anchor = AnchorStyles.None;
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 15F);
            lblName.Location = new Point(674, 23);
            lblName.Name = "lblName";
            lblName.Size = new Size(90, 37);
            lblName.TabIndex = 1;
            lblName.Text = "label1";
            // 
            // lblRole
            // 
            lblRole.Anchor = AnchorStyles.None;
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 15F);
            lblRole.Location = new Point(145, 23);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(90, 37);
            lblRole.TabIndex = 2;
            lblRole.Text = "label2";
            lblRole.Click += lblRole_Click;
            // 
            // btnChangePass
            // 
            btnChangePass.Anchor = AnchorStyles.None;
            btnChangePass.AutoSize = true;
            btnChangePass.Location = new Point(385, 16);
            btnChangePass.Name = "btnChangePass";
            btnChangePass.Size = new Size(203, 61);
            btnChangePass.TabIndex = 3;
            btnChangePass.Text = "🔑 Đổi mật khẩu";
            btnChangePass.UseVisualStyleBackColor = true;
            btnChangePass.Click += btnChangePass_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.None;
            btnLogout.AutoSize = true;
            btnLogout.Location = new Point(98, 16);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(203, 61);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "🚪 Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.None;
            btnExit.AutoSize = true;
            btnExit.Location = new Point(640, 16);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(203, 61);
            btnExit.TabIndex = 5;
            btnExit.Text = "❌ Thoát chương trình";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(lblName);
            panelHeader.Controls.Add(lblRole);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(942, 93);
            panelHeader.TabIndex = 6;
            // 
            // panelFooter
            // 
            panelFooter.Controls.Add(btnLogout);
            panelFooter.Controls.Add(btnExit);
            panelFooter.Controls.Add(btnChangePass);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 416);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(942, 99);
            panelFooter.TabIndex = 7;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(btnRestore);
            panelMain.Controls.Add(btnTheme);
            panelMain.Controls.Add(btnBackup);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 93);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(942, 323);
            panelMain.TabIndex = 8;
            // 
            // btnRestore
            // 
            btnRestore.Anchor = AnchorStyles.None;
            btnRestore.AutoSize = true;
            btnRestore.Location = new Point(575, 49);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(203, 61);
            btnRestore.TabIndex = 8;
            btnRestore.Text = "Khôi phục dữ liệu";
            btnRestore.UseVisualStyleBackColor = true;
            btnRestore.Click += btnRestore_Click;
            // 
            // btnTheme
            // 
            btnTheme.Anchor = AnchorStyles.None;
            btnTheme.AutoSize = true;
            btnTheme.Location = new Point(385, 181);
            btnTheme.Name = "btnTheme";
            btnTheme.Size = new Size(203, 61);
            btnTheme.TabIndex = 7;
            btnTheme.Text = "Giao diện";
            btnTheme.UseVisualStyleBackColor = true;
            btnTheme.Click += btnTheme_Click;
            // 
            // btnBackup
            // 
            btnBackup.Anchor = AnchorStyles.None;
            btnBackup.AutoSize = true;
            btnBackup.Location = new Point(188, 49);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(203, 61);
            btnBackup.TabIndex = 6;
            btnBackup.Text = "Sao lưu dữ liệu";
            btnBackup.UseVisualStyleBackColor = true;
            btnBackup.Click += btnBackup_Click;
            // 
            // CaiDat
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(942, 515);
            Controls.Add(panelMain);
            Controls.Add(panelFooter);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "CaiDat";
            Text = "⚙️ Cài đặt hệ thống";
            Load += CaiDat_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label lblName;
        private Label lblRole;
        private Button btnChangePass;
        private Button btnLogout;
        private Button btnExit;
        private Panel panelHeader;
        private Panel panelFooter;
        private Panel panelMain;
        private Button btnRestore;
        private Button btnTheme;
        private Button btnBackup;
    }
}