namespace Agriculture_System_V1.UserControles.Tasks
{
    partial class ucTask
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
            label1 = new Label();
            linkSelectParcel = new LinkLabel();
            linkSelectPlanting = new LinkLabel();
            lblPlantingId = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            lblParcelId = new Label();
            label2 = new Label();
            lblTaskId = new Label();
            label4 = new Label();
            cbTaskTypeId = new ComboBox();
            label3 = new Label();
            dtpScheduledDate = new DateTimePicker();
            cbStatusId = new ComboBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 241);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 48;
            label1.Text = "Task Type : ";
            // 
            // linkSelectParcel
            // 
            linkSelectParcel.AutoSize = true;
            linkSelectParcel.Location = new Point(196, 182);
            linkSelectParcel.Name = "linkSelectParcel";
            linkSelectParcel.Size = new Size(146, 15);
            linkSelectParcel.TabIndex = 46;
            linkSelectParcel.TabStop = true;
            linkSelectParcel.Text = "Click Here To Select Parcel";
            linkSelectParcel.LinkClicked += linkSelectParcel_LinkClicked;
            // 
            // linkSelectPlanting
            // 
            linkSelectPlanting.AutoSize = true;
            linkSelectPlanting.Location = new Point(196, 206);
            linkSelectPlanting.Name = "linkSelectPlanting";
            linkSelectPlanting.Size = new Size(158, 15);
            linkSelectPlanting.TabIndex = 45;
            linkSelectPlanting.TabStop = true;
            linkSelectPlanting.Text = "Click Here To Select Planting";
            linkSelectPlanting.LinkClicked += linkSelectPlanting_LinkClicked;
            // 
            // lblPlantingId
            // 
            lblPlantingId.AutoSize = true;
            lblPlantingId.Location = new Point(106, 206);
            lblPlantingId.Name = "lblPlantingId";
            lblPlantingId.Size = new Size(30, 15);
            lblPlantingId.TabIndex = 44;
            lblPlantingId.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 206);
            label5.Name = "label5";
            label5.Size = new Size(70, 15);
            label5.TabIndex = 43;
            label5.Text = "Planting Id :";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__15_;
            pictureBox1.Location = new Point(88, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 42;
            pictureBox1.TabStop = false;
            // 
            // lblParcelId
            // 
            lblParcelId.AutoSize = true;
            lblParcelId.Location = new Point(106, 182);
            lblParcelId.Name = "lblParcelId";
            lblParcelId.Size = new Size(30, 15);
            lblParcelId.TabIndex = 41;
            lblParcelId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 182);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 40;
            label2.Text = "Parcel Id : ";
            // 
            // lblTaskId
            // 
            lblTaskId.AutoSize = true;
            lblTaskId.Location = new Point(106, 155);
            lblTaskId.Name = "lblTaskId";
            lblTaskId.Size = new Size(30, 15);
            lblTaskId.TabIndex = 50;
            lblTaskId.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 155);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 49;
            label4.Text = "Task Id : ";
            // 
            // cbTaskTypeId
            // 
            cbTaskTypeId.FormattingEnabled = true;
            cbTaskTypeId.Location = new Point(125, 238);
            cbTaskTypeId.Name = "cbTaskTypeId";
            cbTaskTypeId.Size = new Size(150, 23);
            cbTaskTypeId.TabIndex = 51;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 277);
            label3.Name = "label3";
            label3.Size = new Size(98, 15);
            label3.TabIndex = 52;
            label3.Text = "Scheduled Date : ";
            // 
            // dtpScheduledDate
            // 
            dtpScheduledDate.Format = DateTimePickerFormat.Short;
            dtpScheduledDate.Location = new Point(125, 272);
            dtpScheduledDate.Name = "dtpScheduledDate";
            dtpScheduledDate.Size = new Size(150, 23);
            dtpScheduledDate.TabIndex = 53;
            // 
            // cbStatusId
            // 
            cbStatusId.FormattingEnabled = true;
            cbStatusId.Location = new Point(125, 312);
            cbStatusId.Name = "cbStatusId";
            cbStatusId.Size = new Size(150, 23);
            cbStatusId.TabIndex = 55;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 315);
            label6.Name = "label6";
            label6.Size = new Size(48, 15);
            label6.TabIndex = 54;
            label6.Text = "Status : ";
            // 
            // ucTask
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cbStatusId);
            Controls.Add(label6);
            Controls.Add(dtpScheduledDate);
            Controls.Add(label3);
            Controls.Add(cbTaskTypeId);
            Controls.Add(lblTaskId);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(linkSelectParcel);
            Controls.Add(linkSelectPlanting);
            Controls.Add(lblPlantingId);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(lblParcelId);
            Controls.Add(label2);
            Name = "ucTask";
            Size = new Size(382, 372);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private LinkLabel linkSelectParcel;
        private LinkLabel linkSelectPlanting;
        private Label lblPlantingId;
        private Label label5;
        private PictureBox pictureBox1;
        private Label lblParcelId;
        private Label label2;
        private Label lblTaskId;
        private Label label4;
        private ComboBox cbTaskTypeId;
        private Label label3;
        private DateTimePicker dtpScheduledDate;
        private ComboBox cbStatusId;
        private Label label6;
    }
}
