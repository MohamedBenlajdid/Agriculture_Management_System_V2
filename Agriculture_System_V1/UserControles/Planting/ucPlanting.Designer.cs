namespace Agriculture_System_V1.UserControles.Planting
{
    partial class ucPlanting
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
            linkSelectCrop = new LinkLabel();
            lblCropId = new Label();
            label5 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            lblParcelId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblPlantingId = new Label();
            label6 = new Label();
            linkSelectParcel = new LinkLabel();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            label4 = new Label();
            cbStatusId = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // linkSelectCrop
            // 
            linkSelectCrop.AutoSize = true;
            linkSelectCrop.Location = new Point(199, 197);
            linkSelectCrop.Name = "linkSelectCrop";
            linkSelectCrop.Size = new Size(140, 15);
            linkSelectCrop.TabIndex = 36;
            linkSelectCrop.TabStop = true;
            linkSelectCrop.Text = "Click Here To Select Crop";
            linkSelectCrop.LinkClicked += linkSelectCrop_LinkClicked;
            // 
            // lblCropId
            // 
            lblCropId.AutoSize = true;
            lblCropId.Location = new Point(109, 197);
            lblCropId.Name = "lblCropId";
            lblCropId.Size = new Size(30, 15);
            lblCropId.TabIndex = 35;
            lblCropId.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 197);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 34;
            label5.Text = "Crop Id : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 264);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 32;
            label3.Text = "End Date : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__11_;
            pictureBox1.Location = new Point(98, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 30;
            pictureBox1.TabStop = false;
            // 
            // lblParcelId
            // 
            lblParcelId.AutoSize = true;
            lblParcelId.Location = new Point(109, 173);
            lblParcelId.Name = "lblParcelId";
            lblParcelId.Size = new Size(30, 15);
            lblParcelId.TabIndex = 29;
            lblParcelId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 173);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 28;
            label2.Text = "Parcel Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 235);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 27;
            label1.Text = "Start Date : ";
            // 
            // lblPlantingId
            // 
            lblPlantingId.AutoSize = true;
            lblPlantingId.Location = new Point(109, 148);
            lblPlantingId.Name = "lblPlantingId";
            lblPlantingId.Size = new Size(30, 15);
            lblPlantingId.TabIndex = 38;
            lblPlantingId.Text = "[???]";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 148);
            label6.Name = "label6";
            label6.Size = new Size(73, 15);
            label6.TabIndex = 37;
            label6.Text = "Planting Id : ";
            // 
            // linkSelectParcel
            // 
            linkSelectParcel.AutoSize = true;
            linkSelectParcel.Location = new Point(199, 173);
            linkSelectParcel.Name = "linkSelectParcel";
            linkSelectParcel.Size = new Size(146, 15);
            linkSelectParcel.TabIndex = 39;
            linkSelectParcel.TabStop = true;
            linkSelectParcel.Text = "Click Here To Select Parcel";
            linkSelectParcel.LinkClicked += linkSelectParcel_LinkClicked;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(107, 229);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(200, 23);
            dtpStartDate.TabIndex = 40;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(107, 258);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(200, 23);
            dtpEndDate.TabIndex = 41;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 301);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 42;
            label4.Text = "Status : ";
            // 
            // cbStatusId
            // 
            cbStatusId.FormattingEnabled = true;
            cbStatusId.Location = new Point(107, 293);
            cbStatusId.Name = "cbStatusId";
            cbStatusId.Size = new Size(200, 23);
            cbStatusId.TabIndex = 43;
            // 
            // ucPlanting
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cbStatusId);
            Controls.Add(label4);
            Controls.Add(dtpEndDate);
            Controls.Add(dtpStartDate);
            Controls.Add(linkSelectParcel);
            Controls.Add(lblPlantingId);
            Controls.Add(label6);
            Controls.Add(linkSelectCrop);
            Controls.Add(lblCropId);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(lblParcelId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucPlanting";
            Size = new Size(382, 348);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel linkSelectCrop;
        private Label lblCropId;
        private Label label5;
        private Label label3;
        private PictureBox pictureBox1;
        private Label lblParcelId;
        private Label label2;
        private Label label1;
        private Label lblPlantingId;
        private Label label6;
        private LinkLabel linkSelectParcel;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Label label4;
        private ComboBox cbStatusId;
    }
}
