namespace Agriculture_System_V1.UserControles.Attendences
{
    partial class ucAttendenceDetails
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
            lblWorkerName = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            lblAttendenceId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblHoursWorked = new Label();
            lblWorkDate = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(55, 243);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 49;
            label5.Text = "Date  : ";
            // 
            // lblWorkerName
            // 
            lblWorkerName.AutoSize = true;
            lblWorkerName.Location = new Point(143, 179);
            lblWorkerName.Name = "lblWorkerName";
            lblWorkerName.Size = new Size(30, 15);
            lblWorkerName.TabIndex = 47;
            lblWorkerName.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(55, 179);
            label4.Name = "label4";
            label4.Size = new Size(89, 15);
            label4.TabIndex = 46;
            label4.Text = "Worker Name : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__22_;
            pictureBox1.Location = new Point(92, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 45;
            pictureBox1.TabStop = false;
            // 
            // lblAttendenceId
            // 
            lblAttendenceId.AutoSize = true;
            lblAttendenceId.Location = new Point(143, 152);
            lblAttendenceId.Name = "lblAttendenceId";
            lblAttendenceId.Size = new Size(30, 15);
            lblAttendenceId.TabIndex = 44;
            lblAttendenceId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 152);
            label2.Name = "label2";
            label2.Size = new Size(90, 15);
            label2.TabIndex = 43;
            label2.Text = "Attendence Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 211);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 42;
            label1.Text = "Hours :";
            // 
            // lblHoursWorked
            // 
            lblHoursWorked.AutoSize = true;
            lblHoursWorked.Location = new Point(143, 211);
            lblHoursWorked.Name = "lblHoursWorked";
            lblHoursWorked.Size = new Size(30, 15);
            lblHoursWorked.TabIndex = 52;
            lblHoursWorked.Text = "[???]";
            // 
            // lblWorkDate
            // 
            lblWorkDate.AutoSize = true;
            lblWorkDate.Location = new Point(143, 243);
            lblWorkDate.Name = "lblWorkDate";
            lblWorkDate.Size = new Size(30, 15);
            lblWorkDate.TabIndex = 53;
            lblWorkDate.Text = "[???]";
            // 
            // ucAttendenceDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblWorkDate);
            Controls.Add(lblHoursWorked);
            Controls.Add(label5);
            Controls.Add(lblWorkerName);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(lblAttendenceId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucAttendenceDetails";
            Size = new Size(369, 294);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label5;
        private Label lblWorkerName;
        private Label label4;
        private PictureBox pictureBox1;
        private Label lblAttendenceId;
        private Label label2;
        private Label label1;
        private Label lblHoursWorked;
        private Label lblWorkDate;
    }
}
