namespace Agriculture_System_V1.UserControles.Planting
{
    partial class ucPlantingDetails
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
            label4 = new Label();
            lblPlantingId = new Label();
            label6 = new Label();
            lblCropName = new Label();
            label5 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            lblParcelName = new Label();
            label2 = new Label();
            label1 = new Label();
            lblStartDate = new Label();
            lblStatus = new Label();
            lblEndDate = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 304);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 57;
            label4.Text = "Status : ";
            // 
            // lblPlantingId
            // 
            lblPlantingId.AutoSize = true;
            lblPlantingId.Location = new Point(105, 151);
            lblPlantingId.Name = "lblPlantingId";
            lblPlantingId.Size = new Size(30, 15);
            lblPlantingId.TabIndex = 53;
            lblPlantingId.Text = "[???]";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 151);
            label6.Name = "label6";
            label6.Size = new Size(73, 15);
            label6.TabIndex = 52;
            label6.Text = "Planting Id : ";
            // 
            // lblCropName
            // 
            lblCropName.AutoSize = true;
            lblCropName.Location = new Point(105, 200);
            lblCropName.Name = "lblCropName";
            lblCropName.Size = new Size(30, 15);
            lblCropName.TabIndex = 50;
            lblCropName.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 200);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 49;
            label5.Text = "Crop Id : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 267);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 48;
            label3.Text = "End Date : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__11_;
            pictureBox1.Location = new Point(94, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 47;
            pictureBox1.TabStop = false;
            // 
            // lblParcelName
            // 
            lblParcelName.AutoSize = true;
            lblParcelName.Location = new Point(105, 176);
            lblParcelName.Name = "lblParcelName";
            lblParcelName.Size = new Size(30, 15);
            lblParcelName.TabIndex = 46;
            lblParcelName.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 176);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 45;
            label2.Text = "Parcel Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 238);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 44;
            label1.Text = "Start Date : ";
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(105, 238);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(30, 15);
            lblStartDate.TabIndex = 60;
            lblStartDate.Text = "[???]";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(105, 304);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(30, 15);
            lblStatus.TabIndex = 59;
            lblStatus.Text = "[???]";
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(105, 267);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(30, 15);
            lblEndDate.TabIndex = 58;
            lblEndDate.Text = "[???]";
            // 
            // ucPlantingDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblStartDate);
            Controls.Add(lblStatus);
            Controls.Add(lblEndDate);
            Controls.Add(label4);
            Controls.Add(lblPlantingId);
            Controls.Add(label6);
            Controls.Add(lblCropName);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(lblParcelName);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucPlantingDetails";
            Size = new Size(369, 349);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label lblPlantingId;
        private Label label6;
        private Label lblCropName;
        private Label label5;
        private Label label3;
        private PictureBox pictureBox1;
        private Label lblParcelName;
        private Label label2;
        private Label label1;
        private Label lblStartDate;
        private Label lblStatus;
        private Label lblEndDate;
    }
}
