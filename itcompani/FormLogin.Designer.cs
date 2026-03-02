namespace itcompani
{
    partial class FormLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            pictureBox1 = new PictureBox();
            MainPanel = new Panel();
            TbPasvord = new TextBox();
            TbLogin = new TextBox();
            Lbpasvord = new Label();
            LbLogin = new Label();
            lbTop = new Label();
            BtLog = new Button();
            BtGuest = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            MainPanel.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(167, 13);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // MainPanel
            // 
            MainPanel.Controls.Add(TbPasvord);
            MainPanel.Controls.Add(TbLogin);
            MainPanel.Controls.Add(Lbpasvord);
            MainPanel.Controls.Add(LbLogin);
            MainPanel.Location = new Point(17, 191);
            MainPanel.Margin = new Padding(4);
            MainPanel.Name = "MainPanel";
            MainPanel.Size = new Size(400, 161);
            MainPanel.TabIndex = 1;
            // 
            // TbPasvord
            // 
            TbPasvord.BackColor = Color.White;
            TbPasvord.Location = new Point(50, 106);
            TbPasvord.Margin = new Padding(5);
            TbPasvord.Name = "TbPasvord";
            TbPasvord.Size = new Size(300, 29);
            TbPasvord.TabIndex = 3;
            // 
            // TbLogin
            // 
            TbLogin.BackColor = Color.White;
            TbLogin.Location = new Point(50, 36);
            TbLogin.Margin = new Padding(5);
            TbLogin.Name = "TbLogin";
            TbLogin.Size = new Size(300, 29);
            TbLogin.TabIndex = 2;
            // 
            // Lbpasvord
            // 
            Lbpasvord.AutoSize = true;
            Lbpasvord.Location = new Point(166, 75);
            Lbpasvord.Margin = new Padding(5);
            Lbpasvord.Name = "Lbpasvord";
            Lbpasvord.Size = new Size(69, 21);
            Lbpasvord.TabIndex = 1;
            Lbpasvord.Text = "Пароль";
            // 
            // LbLogin
            // 
            LbLogin.AutoSize = true;
            LbLogin.Location = new Point(170, 5);
            LbLogin.Margin = new Padding(5);
            LbLogin.Name = "LbLogin";
            LbLogin.Size = new Size(61, 21);
            LbLogin.TabIndex = 0;
            LbLogin.Text = "Логин";
            // 
            // lbTop
            // 
            lbTop.AutoSize = true;
            lbTop.Location = new Point(160, 138);
            lbTop.Margin = new Padding(4, 0, 4, 0);
            lbTop.Name = "lbTop";
            lbTop.Size = new Size(115, 21);
            lbTop.TabIndex = 2;
            lbTop.Text = "Авторизация";
            // 
            // BtLog
            // 
            BtLog.BackColor = Color.FromArgb(156, 211, 216);
            BtLog.FlatStyle = FlatStyle.Flat;
            BtLog.Location = new Point(142, 361);
            BtLog.Margin = new Padding(5);
            BtLog.Name = "BtLog";
            BtLog.Size = new Size(150, 30);
            BtLog.TabIndex = 3;
            BtLog.Text = "Войти";
            BtLog.UseVisualStyleBackColor = false;
            BtLog.Click += BtLog_Click;
            // 
            // BtGuest
            // 
            BtGuest.BackColor = Color.FromArgb(156, 211, 216);
            BtGuest.FlatStyle = FlatStyle.Flat;
            BtGuest.Location = new Point(142, 401);
            BtGuest.Margin = new Padding(5);
            BtGuest.Name = "BtGuest";
            BtGuest.Size = new Size(150, 30);
            BtGuest.TabIndex = 4;
            BtGuest.Text = "Войти как гость";
            BtGuest.UseVisualStyleBackColor = false;
            BtGuest.Click += BtGuest_Click;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 242, 242);
            ClientSize = new Size(434, 441);
            Controls.Add(BtGuest);
            Controls.Add(BtLog);
            Controls.Add(lbTop);
            Controls.Add(MainPanel);
            Controls.Add(pictureBox1);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FormLogin";
            Text = "Форма входа";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            MainPanel.ResumeLayout(false);
            MainPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel MainPanel;
        private Label lbTop;
        private TextBox TbPasvord;
        private TextBox TbLogin;
        private Label Lbpasvord;
        private Label LbLogin;
        private Button BtLog;
        private Button BtGuest;
    }
}