namespace Agriculture_System_V1.UserControles.Attendences
{
    partial class ucAttendence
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
            lblWorkerId = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            lblAttendenceId = new Label();
            label2 = new Label();
            label1 = new Label();
            nudHoursWorked = new NumericUpDown();
            dtpWorkingDate = new DateTimePicker();
            linkSelectWorker = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHoursWorked).BeginInit();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 240);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 60;
            label5.Text = "Date  : ";
            // 
            // lblWorkerId
            // 
            lblWorkerId.AutoSize = true;
            lblWorkerId.Location = new Point(122, 176);
            lblWorkerId.Name = "lblWorkerId";
            lblWorkerId.Size = new Size(30, 15);
            lblWorkerId.TabIndex = 59;
            lblWorkerId.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 176);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 58;
            label4.Text = "Worker Id : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__22_;
            pictureBox1.Location = new Point(77, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 57;
            pictureBox1.TabStop = false;
            // 
            // lblAttendenceId
            // 
            lblAttendenceId.AutoSize = true;
            lblAttendenceId.Location = new Point(122, 149);
            lblAttendenceId.Name = "lblAttendenceId";
            lblAttendenceId.Size = new Size(30, 15);
            lblAttendenceId.TabIndex = 56;
            lblAttendenceId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 149);
            label2.Name = "label2";
            label2.Size = new Size(90, 15);
            label2.TabIndex = 55;
            label2.Text = "Attendence Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 208);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 54;
            label1.Text = "Hours :";
            // 
            // nudHoursWorked
            // 
            nudHoursWorked.Location = new Point(122, 206);
            nudHoursWorked.Name = "nudHoursWorked";
            nudHoursWorked.Size = new Size(120, 23);
            nudHoursWorked.TabIndex = 63;
            // 
            // dtpWorkingDate
            // 
            dtpWorkingDate.Format = DateTimePickerFormat.Short;
            dtpWorkingDate.Location = new Point(122, 240);
            dtpWorkingDate.Name = "dtpWorkingDate";
            dtpWorkingDate.Size = new Size(137, 23);
            dtpWorkingDate.TabIndex = 64;
            // 
            // linkSelectWorker
            // 
            linkSelectWorker.AutoSize = true;
            linkSelectWorker.Location = new Point(199, 176);
            linkSelectWorker.Name = "linkSelectWorker";
            linkSelectWorker.Size = new Size(79, 15);
            linkSelectWorker.TabIndex = 65;
            linkSelectWorker.TabStop = true;
            linkSelectWorker.Text = "Select Worker";
            linkSelectWorker.LinkClicked += linkSelectWorker_LinkClicked;
            // 
            // ucAttendence
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(linkSelectWorker);
            Controls.Add(dtpWorkingDate);
            Controls.Add(nudHoursWorked);
            Controls.Add(label5);
            Controls.Add(lblWorkerId);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(lblAttendenceId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucAttendence";
            Size = new Size(362, 300);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHoursWorked).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label lblWorkerId;
        private Label label4;
        private PictureBox pictureBox1;
        private Label lblAttendenceId;
        private Label label2;
        private Label label1;
        private NumericUpDown nudHoursWorked;
        private DateTimePicker dtpWorkingDate;
        private LinkLabel linkSelectWorker;
    }
}
