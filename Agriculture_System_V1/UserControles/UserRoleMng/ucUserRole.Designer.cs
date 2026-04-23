namespace Agriculture_System_V1.UserControles.UserRoleMng
{
    partial class ucUserRole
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
            gbUserRole = new GroupBox();
            cbRoles1 = new Agriculture_System_V1.CustomControles.cbRoles();
            label3 = new Label();
            lblUserId = new Label();
            label1 = new Label();
            gbUserRole.SuspendLayout();
            SuspendLayout();
            // 
            // gbUserRole
            // 
            gbUserRole.Controls.Add(cbRoles1);
            gbUserRole.Controls.Add(label3);
            gbUserRole.Controls.Add(lblUserId);
            gbUserRole.Controls.Add(label1);
            gbUserRole.Location = new Point(3, 3);
            gbUserRole.Name = "gbUserRole";
            gbUserRole.Size = new Size(376, 101);
            gbUserRole.TabIndex = 0;
            gbUserRole.TabStop = false;
            gbUserRole.Text = "Select User Role : ";
            // 
            // cbRoles1
            // 
            cbRoles1.DropDownStyle = ComboBoxStyle.DropDownList;
            cbRoles1.FormattingEnabled = true;
            cbRoles1.Location = new Point(86, 51);
            cbRoles1.Name = "cbRoles1";
            cbRoles1.Size = new Size(121, 23);
            cbRoles1.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 54);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 2;
            label3.Text = "Role : ";
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Location = new Point(86, 28);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(30, 15);
            lblUserId.TabIndex = 1;
            lblUserId.Text = "[???]";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 28);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 0;
            label1.Text = "User ID : ";
            // 
            // ucUserRole
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gbUserRole);
            Name = "ucUserRole";
            Size = new Size(382, 107);
            gbUserRole.ResumeLayout(false);
            gbUserRole.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbUserRole;
        private Label lblUserId;
        private Label label1;
        private Label label3;
        private CustomControles.cbRoles cbRoles1;
    }
}
