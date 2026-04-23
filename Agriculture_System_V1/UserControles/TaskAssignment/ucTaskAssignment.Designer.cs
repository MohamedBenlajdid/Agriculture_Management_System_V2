namespace Agriculture_System_V1.UserControles.TaskAssignment
{
    partial class ucTaskAssignment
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
            linkSelectTask = new LinkLabel();
            linkSelectWorker = new LinkLabel();
            lblWorkerId = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            lblTaskId = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // linkSelectTask
            // 
            linkSelectTask.AutoSize = true;
            linkSelectTask.Location = new Point(189, 176);
            linkSelectTask.Name = "linkSelectTask";
            linkSelectTask.Size = new Size(137, 15);
            linkSelectTask.TabIndex = 48;
            linkSelectTask.TabStop = true;
            linkSelectTask.Text = "Click Here To Select Task";
            linkSelectTask.LinkClicked += linkSelectTask_LinkClicked;
            // 
            // linkSelectWorker
            // 
            linkSelectWorker.AutoSize = true;
            linkSelectWorker.Location = new Point(189, 200);
            linkSelectWorker.Name = "linkSelectWorker";
            linkSelectWorker.Size = new Size(152, 15);
            linkSelectWorker.TabIndex = 45;
            linkSelectWorker.TabStop = true;
            linkSelectWorker.Text = "Click Here To Select Worker";
            linkSelectWorker.LinkClicked += linkSelectWorker_LinkClicked;
            // 
            // lblWorkerId
            // 
            lblWorkerId.AutoSize = true;
            lblWorkerId.Location = new Point(99, 200);
            lblWorkerId.Name = "lblWorkerId";
            lblWorkerId.Size = new Size(30, 15);
            lblWorkerId.TabIndex = 44;
            lblWorkerId.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 200);
            label5.Name = "label5";
            label5.Size = new Size(67, 15);
            label5.TabIndex = 43;
            label5.Text = "Worker Id : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__16_;
            pictureBox1.Location = new Point(88, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 42;
            pictureBox1.TabStop = false;
            // 
            // lblTaskId
            // 
            lblTaskId.AutoSize = true;
            lblTaskId.Location = new Point(99, 176);
            lblTaskId.Name = "lblTaskId";
            lblTaskId.Size = new Size(30, 15);
            lblTaskId.TabIndex = 41;
            lblTaskId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 176);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 40;
            label2.Text = "Task Id : ";
            // 
            // ucTaskAssignment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(linkSelectTask);
            Controls.Add(linkSelectWorker);
            Controls.Add(lblWorkerId);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(lblTaskId);
            Controls.Add(label2);
            Name = "ucTaskAssignment";
            Size = new Size(359, 270);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel linkSelectTask;
        private LinkLabel linkSelectWorker;
        private Label lblWorkerId;
        private Label label5;
        private PictureBox pictureBox1;
        private Label lblTaskId;
        private Label label2;
    }
}
