namespace Agriculture_System_V1.UserControles.Harvests
{
    partial class ucHarvest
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
            lblHarvestId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblPlantingId = new Label();
            label4 = new Label();
            nudQuantity = new NumericUpDown();
            label3 = new Label();
            txtUnit = new TextBox();
            label5 = new Label();
            dtpHarvestDate = new DateTimePicker();
            linkSelectPlanting = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__10_;
            pictureBox1.Location = new Point(89, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // lblHarvestId
            // 
            lblHarvestId.AutoSize = true;
            lblHarvestId.Location = new Point(105, 149);
            lblHarvestId.Name = "lblHarvestId";
            lblHarvestId.Size = new Size(30, 15);
            lblHarvestId.TabIndex = 19;
            lblHarvestId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 149);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 18;
            label2.Text = "Harvest Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 208);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 17;
            label1.Text = "Quantity : ";
            // 
            // lblPlantingId
            // 
            lblPlantingId.AutoSize = true;
            lblPlantingId.Location = new Point(105, 176);
            lblPlantingId.Name = "lblPlantingId";
            lblPlantingId.Size = new Size(30, 15);
            lblPlantingId.TabIndex = 23;
            lblPlantingId.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 176);
            label4.Name = "label4";
            label4.Size = new Size(73, 15);
            label4.TabIndex = 22;
            label4.Text = "Planting Id : ";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(105, 206);
            nudQuantity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(85, 23);
            nudQuantity.TabIndex = 24;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 237);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 25;
            label3.Text = "Unit : ";
            // 
            // txtUnit
            // 
            txtUnit.Location = new Point(105, 234);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(85, 23);
            txtUnit.TabIndex = 26;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 266);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 27;
            label5.Text = "Date  : ";
            // 
            // dtpHarvestDate
            // 
            dtpHarvestDate.Format = DateTimePickerFormat.Short;
            dtpHarvestDate.Location = new Point(105, 263);
            dtpHarvestDate.Name = "dtpHarvestDate";
            dtpHarvestDate.Size = new Size(144, 23);
            dtpHarvestDate.TabIndex = 28;
            // 
            // linkSelectPlanting
            // 
            linkSelectPlanting.AutoSize = true;
            linkSelectPlanting.Location = new Point(165, 176);
            linkSelectPlanting.Name = "linkSelectPlanting";
            linkSelectPlanting.Size = new Size(161, 15);
            linkSelectPlanting.TabIndex = 29;
            linkSelectPlanting.TabStop = true;
            linkSelectPlanting.Text = "Click Here To Select Planting.";
            linkSelectPlanting.LinkClicked += linkSelectPlanting_LinkClicked;
            // 
            // ucHarvest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(linkSelectPlanting);
            Controls.Add(dtpHarvestDate);
            Controls.Add(label5);
            Controls.Add(txtUnit);
            Controls.Add(label3);
            Controls.Add(nudQuantity);
            Controls.Add(lblPlantingId);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(lblHarvestId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucHarvest";
            Size = new Size(355, 319);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblHarvestId;
        private Label label2;
        private Label label1;
        private Label lblPlantingId;
        private Label label4;
        private NumericUpDown nudQuantity;
        private Label label3;
        private TextBox txtUnit;
        private Label label5;
        private DateTimePicker dtpHarvestDate;
        private LinkLabel linkSelectPlanting;
    }
}
