namespace Agriculture_System_V1.UserControles.Crops
{
    partial class ucCropDetails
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
            label3 = new Label();
            pictureBox1 = new PictureBox();
            lblCropId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblName = new Label();
            lblDefaultUnit = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 189);
            label3.Name = "label3";
            label3.Size = new Size(79, 15);
            label3.TabIndex = 24;
            label3.Text = "Default Unit : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__8_;
            pictureBox1.Location = new Point(85, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(162, 91);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            // 
            // lblCropId
            // 
            lblCropId.AutoSize = true;
            lblCropId.Location = new Point(105, 131);
            lblCropId.Name = "lblCropId";
            lblCropId.Size = new Size(30, 15);
            lblCropId.TabIndex = 21;
            lblCropId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 131);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 20;
            label2.Text = "Crop Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 160);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 19;
            label1.Text = "Name : ";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(105, 160);
            lblName.Name = "lblName";
            lblName.Size = new Size(30, 15);
            lblName.TabIndex = 25;
            lblName.Text = "[???]";
            // 
            // lblDefaultUnit
            // 
            lblDefaultUnit.AutoSize = true;
            lblDefaultUnit.Location = new Point(105, 189);
            lblDefaultUnit.Name = "lblDefaultUnit";
            lblDefaultUnit.Size = new Size(30, 15);
            lblDefaultUnit.TabIndex = 26;
            lblDefaultUnit.Text = "[???]";
            // 
            // ucCropDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblDefaultUnit);
            Controls.Add(lblName);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(lblCropId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucCropDetails";
            Size = new Size(328, 243);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private PictureBox pictureBox1;
        private Label lblCropId;
        private Label label2;
        private Label label1;
        private Label lblName;
        private Label lblDefaultUnit;
    }
}
