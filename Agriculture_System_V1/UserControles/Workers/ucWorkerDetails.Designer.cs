namespace Agriculture_System_V1.UserControles.Workers
{
    partial class ucWorkerDetails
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
            lblFarmName = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            lblWorkerId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblFullName = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblFarmName
            // 
            lblFarmName.AutoSize = true;
            lblFarmName.Location = new Point(108, 164);
            lblFarmName.Name = "lblFarmName";
            lblFarmName.Size = new Size(30, 15);
            lblFarmName.TabIndex = 26;
            lblFarmName.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 164);
            label4.Name = "label4";
            label4.Size = new Size(75, 15);
            label4.TabIndex = 25;
            label4.Text = "Farm Name :";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__12_;
            pictureBox1.Location = new Point(84, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(215, 114);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 23;
            pictureBox1.TabStop = false;
            // 
            // lblWorkerId
            // 
            lblWorkerId.AutoSize = true;
            lblWorkerId.Location = new Point(108, 132);
            lblWorkerId.Name = "lblWorkerId";
            lblWorkerId.Size = new Size(30, 15);
            lblWorkerId.TabIndex = 22;
            lblWorkerId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 132);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 21;
            label2.Text = "Worker Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 200);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 20;
            label1.Text = "Full Name : ";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(108, 200);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(30, 15);
            lblFullName.TabIndex = 27;
            lblFullName.Text = "[???]";
            // 
            // ucWorkerDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblFullName);
            Controls.Add(lblFarmName);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(lblWorkerId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucWorkerDetails";
            Size = new Size(385, 257);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFarmName;
        private Label label4;
        private PictureBox pictureBox1;
        private Label lblWorkerId;
        private Label label2;
        private Label label1;
        private Label lblFullName;
    }
}
