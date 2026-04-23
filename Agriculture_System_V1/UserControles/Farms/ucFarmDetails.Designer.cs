namespace Agriculture_System_V1.UserControles.Farms
{
    partial class ucFarmDetails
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
            pictureBox1 = new PictureBox();
            lblFarmId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblName = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__7_;
            pictureBox1.Location = new Point(81, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // lblFarmId
            // 
            lblFarmId.AutoSize = true;
            lblFarmId.Location = new Point(98, 147);
            lblFarmId.Name = "lblFarmId";
            lblFarmId.Size = new Size(30, 15);
            lblFarmId.TabIndex = 19;
            lblFarmId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 147);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 18;
            label2.Text = "Farm Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 176);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 17;
            label1.Text = "Name : ";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(98, 176);
            lblName.Name = "lblName";
            lblName.Size = new Size(30, 15);
            lblName.TabIndex = 21;
            lblName.Text = "[???]";
            // 
            // ucFarmDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblName);
            Controls.Add(pictureBox1);
            Controls.Add(lblFarmId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucFarmDetails";
            Size = new Size(360, 226);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblFarmId;
        private Label label2;
        private Label label1;
        private Label lblName;
    }
}
