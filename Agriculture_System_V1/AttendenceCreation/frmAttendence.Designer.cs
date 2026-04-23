namespace Agriculture_System_V1.AttendenceCreation
{
    partial class frmAttendence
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnNew = new Button();
            btnSave = new Button();
            ucAttendence1 = new Agriculture_System_V1.UserControles.Attendences.ucAttendence();
            SuspendLayout();
            // 
            // btnNew
            // 
            btnNew.Location = new Point(252, 311);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 7;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(313, 311);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(55, 33);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ucAttendence1
            // 
            ucAttendence1.Location = new Point(11, 5);
            ucAttendence1.Name = "ucAttendence1";
            ucAttendence1.Size = new Size(362, 300);
            ucAttendence1.TabIndex = 8;
            // 
            // frmAttendence
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 362);
            Controls.Add(ucAttendence1);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmAttendence";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmAttendence";
            ResumeLayout(false);
        }

        #endregion

        private Button btnNew;
        private Button btnSave;
        private UserControles.Attendences.ucAttendence ucAttendence1;
    }
}