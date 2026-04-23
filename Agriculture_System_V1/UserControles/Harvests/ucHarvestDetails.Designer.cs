namespace Agriculture_System_V1.UserControles.Harvests
{
    partial class ucHarvestDetails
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
            label5 = new Label();
            label3 = new Label();
            lblCropName = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            lblHarvestId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblUnit = new Label();
            lblQuantity = new Label();
            lblHarvestDate = new Label();
            lblParcelName = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 287);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 39;
            label5.Text = "Date  : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 258);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 37;
            label3.Text = "Unit : ";
            // 
            // lblCropName
            // 
            lblCropName.AutoSize = true;
            lblCropName.Location = new Point(99, 179);
            lblCropName.Name = "lblCropName";
            lblCropName.Size = new Size(30, 15);
            lblCropName.TabIndex = 35;
            lblCropName.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(11, 179);
            label4.Name = "label4";
            label4.Size = new Size(80, 15);
            label4.TabIndex = 34;
            label4.Text = "Crop Name  : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__10_;
            pictureBox1.Location = new Point(83, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 33;
            pictureBox1.TabStop = false;
            // 
            // lblHarvestId
            // 
            lblHarvestId.AutoSize = true;
            lblHarvestId.Location = new Point(99, 152);
            lblHarvestId.Name = "lblHarvestId";
            lblHarvestId.Size = new Size(30, 15);
            lblHarvestId.TabIndex = 32;
            lblHarvestId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 152);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 31;
            label2.Text = "Harvest Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 229);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 30;
            label1.Text = "Quantity : ";
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Location = new Point(99, 256);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(30, 15);
            lblUnit.TabIndex = 41;
            lblUnit.Text = "[???]";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(99, 229);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(30, 15);
            lblQuantity.TabIndex = 40;
            lblQuantity.Text = "[???]";
            // 
            // lblHarvestDate
            // 
            lblHarvestDate.AutoSize = true;
            lblHarvestDate.Location = new Point(99, 287);
            lblHarvestDate.Name = "lblHarvestDate";
            lblHarvestDate.Size = new Size(30, 15);
            lblHarvestDate.TabIndex = 42;
            lblHarvestDate.Text = "[???]";
            // 
            // lblParcelName
            // 
            lblParcelName.AutoSize = true;
            lblParcelName.Location = new Point(99, 204);
            lblParcelName.Name = "lblParcelName";
            lblParcelName.Size = new Size(30, 15);
            lblParcelName.TabIndex = 44;
            lblParcelName.Text = "[???]";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(11, 204);
            label7.Name = "label7";
            label7.Size = new Size(83, 15);
            label7.TabIndex = 43;
            label7.Text = "Parcel Name : ";
            // 
            // ucHarvestDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblParcelName);
            Controls.Add(label7);
            Controls.Add(lblHarvestDate);
            Controls.Add(lblUnit);
            Controls.Add(lblQuantity);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(lblCropName);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(lblHarvestId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucHarvestDetails";
            Size = new Size(357, 327);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label3;
        private Label lblCropName;
        private Label label4;
        private PictureBox pictureBox1;
        private Label lblHarvestId;
        private Label label2;
        private Label label1;
        private Label lblUnit;
        private Label lblQuantity;
        private Label lblHarvestDate;
        private Label lblParcelName;
        private Label label7;
    }
}
