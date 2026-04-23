namespace Agriculture_System_V1.MainForm
{
    partial class frmMainForm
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
            lblMainTitle = new Label();
            pnlSidePanel = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            pictureBox2 = new PictureBox();
            ucUserDashboard1 = new Agriculture_System_V1.UserControles.UserRoleMng.ucUserDashboard();
            linkLabel1 = new LinkLabel();
            linkLabel2 = new LinkLabel();
            pnlSidePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblMainTitle
            // 
            lblMainTitle.AutoSize = true;
            lblMainTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblMainTitle.ForeColor = Color.DarkOliveGreen;
            lblMainTitle.Location = new Point(221, 9);
            lblMainTitle.Name = "lblMainTitle";
            lblMainTitle.Size = new Size(389, 32);
            lblMainTitle.TabIndex = 0;
            lblMainTitle.Text = "Agriculture System Management";
            // 
            // pnlSidePanel
            // 
            pnlSidePanel.Controls.Add(pictureBox1);
            pnlSidePanel.Controls.Add(button1);
            pnlSidePanel.Controls.Add(button2);
            pnlSidePanel.Dock = DockStyle.Left;
            pnlSidePanel.Location = new Point(0, 0);
            pnlSidePanel.Name = "pnlSidePanel";
            pnlSidePanel.Size = new Size(166, 450);
            pnlSidePanel.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__3_;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(135, 98);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(3, 107);
            button1.Name = "button1";
            button1.Size = new Size(163, 32);
            button1.TabIndex = 7;
            button1.Text = "Farm Management";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(3, 145);
            button2.Name = "button2";
            button2.Size = new Size(163, 32);
            button2.TabIndex = 8;
            button2.Text = "Stations Management";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.pngwing_com__2_;
            pictureBox2.Location = new Point(315, 144);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(316, 285);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // ucUserDashboard1
            // 
            ucUserDashboard1.BorderStyle = BorderStyle.FixedSingle;
            ucUserDashboard1.Location = new Point(193, 55);
            ucUserDashboard1.Name = "ucUserDashboard1";
            ucUserDashboard1.Size = new Size(511, 74);
            ucUserDashboard1.TabIndex = 4;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(193, 144);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(71, 15);
            linkLabel1.TabIndex = 5;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Update User";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.Location = new Point(198, 165);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(58, 15);
            linkLabel2.TabIndex = 6;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "View User";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // frmMainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(716, 450);
            Controls.Add(linkLabel2);
            Controls.Add(linkLabel1);
            Controls.Add(ucUserDashboard1);
            Controls.Add(pnlSidePanel);
            Controls.Add(pictureBox2);
            Controls.Add(lblMainTitle);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMainForm";
            Load += frmMainForm_Load;
            pnlSidePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMainTitle;
        private FlowLayoutPanel pnlSidePanel;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private UserControles.UserRoleMng.ucUserDashboard ucUserDashboard1;
        private LinkLabel linkLabel1;
        private LinkLabel linkLabel2;
        private Button button1;
        private Button button2;
    }
}