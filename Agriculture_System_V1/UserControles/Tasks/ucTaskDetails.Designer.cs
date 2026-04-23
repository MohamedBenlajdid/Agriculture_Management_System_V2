namespace Agriculture_System_V1.UserControles.Tasks
{
    partial class ucTaskDetails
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
            label6 = new Label();
            label3 = new Label();
            lblTaskId = new Label();
            label4 = new Label();
            label1 = new Label();
            lblPlantingId = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            lblParcelName = new Label();
            label2 = new Label();
            lblTaskType = new Label();
            lblStatus = new Label();
            lblScheduledDate = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 315);
            label6.Name = "label6";
            label6.Size = new Size(48, 15);
            label6.TabIndex = 69;
            label6.Text = "Status : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 277);
            label3.Name = "label3";
            label3.Size = new Size(98, 15);
            label3.TabIndex = 67;
            label3.Text = "Scheduled Date : ";
            // 
            // lblTaskId
            // 
            lblTaskId.AutoSize = true;
            lblTaskId.Location = new Point(103, 155);
            lblTaskId.Name = "lblTaskId";
            lblTaskId.Size = new Size(30, 15);
            lblTaskId.TabIndex = 65;
            lblTaskId.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 155);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 64;
            label4.Text = "Task Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 241);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 63;
            label1.Text = "Task Type : ";
            // 
            // lblPlantingId
            // 
            lblPlantingId.AutoSize = true;
            lblPlantingId.Location = new Point(103, 206);
            lblPlantingId.Name = "lblPlantingId";
            lblPlantingId.Size = new Size(30, 15);
            lblPlantingId.TabIndex = 60;
            lblPlantingId.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 206);
            label5.Name = "label5";
            label5.Size = new Size(70, 15);
            label5.TabIndex = 59;
            label5.Text = "Planting Id :";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__15_;
            pictureBox1.Location = new Point(85, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 58;
            pictureBox1.TabStop = false;
            // 
            // lblParcelName
            // 
            lblParcelName.AutoSize = true;
            lblParcelName.Location = new Point(103, 182);
            lblParcelName.Name = "lblParcelName";
            lblParcelName.Size = new Size(30, 15);
            lblParcelName.TabIndex = 57;
            lblParcelName.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 182);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 56;
            label2.Text = "Parcel Name : ";
            // 
            // lblTaskType
            // 
            lblTaskType.AutoSize = true;
            lblTaskType.Location = new Point(141, 241);
            lblTaskType.Name = "lblTaskType";
            lblTaskType.Size = new Size(30, 15);
            lblTaskType.TabIndex = 72;
            lblTaskType.Text = "[???]";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(141, 315);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(30, 15);
            lblStatus.TabIndex = 71;
            lblStatus.Text = "[???]";
            // 
            // lblScheduledDate
            // 
            lblScheduledDate.AutoSize = true;
            lblScheduledDate.Location = new Point(141, 277);
            lblScheduledDate.Name = "lblScheduledDate";
            lblScheduledDate.Size = new Size(30, 15);
            lblScheduledDate.TabIndex = 70;
            lblScheduledDate.Text = "[???]";
            // 
            // ucTaskDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblTaskType);
            Controls.Add(lblStatus);
            Controls.Add(lblScheduledDate);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(lblTaskId);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(lblPlantingId);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(lblParcelName);
            Controls.Add(label2);
            Name = "ucTaskDetails";
            Size = new Size(361, 367);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label6;
        private Label label3;
        private Label lblTaskId;
        private Label label4;
        private Label label1;
        private Label lblPlantingId;
        private Label label5;
        private PictureBox pictureBox1;
        private Label lblParcelName;
        private Label label2;
        private Label lblTaskType;
        private Label lblStatus;
        private Label lblScheduledDate;
    }
}
