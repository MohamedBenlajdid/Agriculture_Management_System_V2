namespace Agriculture_System_V1.TaskAssignmentCreation
{
    partial class frmTaskAssignment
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
            ucTaskAssignment1 = new Agriculture_System_V1.UserControles.TaskAssignment.ucTaskAssignment();
            SuspendLayout();
            // 
            // btnNew
            // 
            btnNew.Location = new Point(233, 277);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 16;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(294, 277);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(55, 33);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ucTaskAssignment1
            // 
            ucTaskAssignment1.Location = new Point(0, 1);
            ucTaskAssignment1.Name = "ucTaskAssignment1";
            ucTaskAssignment1.Size = new Size(359, 270);
            ucTaskAssignment1.TabIndex = 17;
            // 
            // frmTaskAssignment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(365, 319);
            Controls.Add(ucTaskAssignment1);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmTaskAssignment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmTaskAssignment";
            ResumeLayout(false);
        }

        #endregion

        private Button btnNew;
        private Button btnSave;
        private UserControles.TaskAssignment.ucTaskAssignment ucTaskAssignment1;
    }
}