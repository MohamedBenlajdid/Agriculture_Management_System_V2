namespace Agriculture_System_V1.UserAccountManagement
{
    partial class frmUserAccount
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
            ucPerson1 = new Agriculture_System_V1.UserControles.ucPerson.ucPerson();
            ucUserRole1 = new Agriculture_System_V1.UserControles.UserRoleMng.ucUserRole();
            ucUser1 = new Agriculture_System_V1.UserControles.Users.ucUser();
            btnSave = new Button();
            SuspendLayout();
            // 
            // ucPerson1
            // 
            ucPerson1.Location = new Point(1, 2);
            ucPerson1.Name = "ucPerson1";
            ucPerson1.Size = new Size(443, 296);
            ucPerson1.TabIndex = 0;
            // 
            // ucUserRole1
            // 
            ucUserRole1.Location = new Point(1, 397);
            ucUserRole1.Name = "ucUserRole1";
            ucUserRole1.Size = new Size(382, 107);
            ucUserRole1.TabIndex = 1;
            // 
            // ucUser1
            // 
            ucUser1.Location = new Point(5, 257);
            ucUser1.Name = "ucUser1";
            ucUser1.Size = new Size(449, 146);
            ucUser1.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(392, 440);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 45);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // frmUserAccount
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(479, 516);
            Controls.Add(btnSave);
            Controls.Add(ucUser1);
            Controls.Add(ucUserRole1);
            Controls.Add(ucPerson1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmUserAccount";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Account :";
            ResumeLayout(false);
        }

        #endregion

        private UserControles.ucPerson.ucPerson ucPerson1;
        private UserControles.UserRoleMng.ucUserRole ucUserRole1;
        private UserControles.Users.ucUser ucUser1;
        private Button btnSave;
    }
}