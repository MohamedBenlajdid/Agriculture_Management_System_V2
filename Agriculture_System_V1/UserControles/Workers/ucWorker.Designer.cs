namespace Agriculture_System_V1.UserControles.Workers
{
    partial class ucWorker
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtFullName = new TextBox();
            pictureBox1 = new PictureBox();
            lblWorkerId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblFarmId = new Label();
            label4 = new Label();
            linkSelectFarm = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(107, 197);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(215, 23);
            txtFullName.TabIndex = 16;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__12_;
            pictureBox1.Location = new Point(83, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(215, 114);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // lblWorkerId
            // 
            lblWorkerId.AutoSize = true;
            lblWorkerId.Location = new Point(107, 132);
            lblWorkerId.Name = "lblWorkerId";
            lblWorkerId.Size = new Size(30, 15);
            lblWorkerId.TabIndex = 14;
            lblWorkerId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 132);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 13;
            label2.Text = "Worker Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 200);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 12;
            label1.Text = "Full Name : ";
            // 
            // lblFarmId
            // 
            lblFarmId.AutoSize = true;
            lblFarmId.Location = new Point(107, 164);
            lblFarmId.Name = "lblFarmId";
            lblFarmId.Size = new Size(30, 15);
            lblFarmId.TabIndex = 18;
            lblFarmId.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 164);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 17;
            label4.Text = "Farm Id :";
            // 
            // linkSelectFarm
            // 
            linkSelectFarm.AutoSize = true;
            linkSelectFarm.Location = new Point(178, 164);
            linkSelectFarm.Name = "linkSelectFarm";
            linkSelectFarm.Size = new Size(144, 15);
            linkSelectFarm.TabIndex = 19;
            linkSelectFarm.TabStop = true;
            linkSelectFarm.Text = "Click Here To Select Farm.";
            linkSelectFarm.LinkClicked += linkSelectFarm_LinkClicked;
            // 
            // ucWorker
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(linkSelectFarm);
            Controls.Add(lblFarmId);
            Controls.Add(label4);
            Controls.Add(txtFullName);
            Controls.Add(pictureBox1);
            Controls.Add(lblWorkerId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucWorker";
            Size = new Size(367, 263);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFullName;
        private PictureBox pictureBox1;
        private Label lblWorkerId;
        private Label label2;
        private Label label1;
        private Label lblFarmId;
        private Label label4;
        private LinkLabel linkSelectFarm;
    }
}
