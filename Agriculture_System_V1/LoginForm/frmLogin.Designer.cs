namespace Agriculture_System_V1.LoginForm
{
    partial class frmLogin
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
            gbLoginInfos = new GroupBox();
            chkRememberMe = new CheckBox();
            btnShowHide = new Button();
            btnLogin = new Button();
            txtPassword = new TextBox();
            label2 = new Label();
            txtUsername = new TextBox();
            label1 = new Label();
            btnCreateeAcoount = new Button();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            gbLoginInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // gbLoginInfos
            // 
            gbLoginInfos.Controls.Add(chkRememberMe);
            gbLoginInfos.Controls.Add(btnShowHide);
            gbLoginInfos.Controls.Add(btnLogin);
            gbLoginInfos.Controls.Add(txtPassword);
            gbLoginInfos.Controls.Add(label2);
            gbLoginInfos.Controls.Add(txtUsername);
            gbLoginInfos.Controls.Add(label1);
            gbLoginInfos.Location = new Point(274, 106);
            gbLoginInfos.Name = "gbLoginInfos";
            gbLoginInfos.Size = new Size(376, 226);
            gbLoginInfos.TabIndex = 0;
            gbLoginInfos.TabStop = false;
            gbLoginInfos.Text = "Login Infos : ";
            // 
            // chkRememberMe
            // 
            chkRememberMe.AutoSize = true;
            chkRememberMe.Location = new Point(95, 160);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(104, 19);
            chkRememberMe.TabIndex = 6;
            chkRememberMe.Text = "Remember Me";
            chkRememberMe.UseVisualStyleBackColor = true;
            // 
            // btnShowHide
            // 
            btnShowHide.Location = new Point(301, 12);
            btnShowHide.Name = "btnShowHide";
            btnShowHide.Size = new Size(75, 23);
            btnShowHide.TabIndex = 5;
            btnShowHide.Text = "Hide";
            btnShowHide.UseVisualStyleBackColor = true;
            btnShowHide.Click += btnShowHide_Click;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(283, 135);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 23);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(142, 94);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(182, 23);
            txtPassword.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 97);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 2;
            label2.Text = "Password : ";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(142, 53);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(182, 23);
            txtUsername.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 56);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 0;
            label1.Text = "Username : ";
            // 
            // btnCreateeAcoount
            // 
            btnCreateeAcoount.Location = new Point(319, 354);
            btnCreateeAcoount.Name = "btnCreateeAcoount";
            btnCreateeAcoount.Size = new Size(94, 23);
            btnCreateeAcoount.TabIndex = 5;
            btnCreateeAcoount.Text = "New Account";
            btnCreateeAcoount.UseVisualStyleBackColor = true;
            btnCreateeAcoount.Click += btnCreateeAcoount_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__2_;
            pictureBox1.Location = new Point(12, 84);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(244, 272);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Green;
            label3.Location = new Point(30, 9);
            label3.Name = "label3";
            label3.Size = new Size(620, 50);
            label3.TabIndex = 7;
            label3.Text = "Agriculture Management System";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(662, 428);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(btnCreateeAcoount);
            Controls.Add(gbLoginInfos);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmLogin";
            Load += frmLogin_Load;
            gbLoginInfos.ResumeLayout(false);
            gbLoginInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbLoginInfos;
        private TextBox txtUsername;
        private Label label1;
        private CheckBox chkRememberMe;
        private Button btnShowHide;
        private Button btnLogin;
        private TextBox txtPassword;
        private Label label2;
        private Button btnCreateeAcoount;
        private PictureBox pictureBox1;
        private Label label3;
    }
}