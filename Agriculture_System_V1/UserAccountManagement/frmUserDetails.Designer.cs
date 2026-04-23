namespace Agriculture_System_V1.UserAccountManagement
{
    partial class frmUserDetails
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
            ucUserDetails1 = new Agriculture_System_V1.UserControles.Users.ucUserDetails();
            SuspendLayout();
            // 
            // ucUserDetails1
            // 
            ucUserDetails1.Location = new Point(3, 1);
            ucUserDetails1.Name = "ucUserDetails1";
            ucUserDetails1.Size = new Size(393, 372);
            ucUserDetails1.TabIndex = 0;
            // 
            // frmUserDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(403, 382);
            Controls.Add(ucUserDetails1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmUserDetails";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmUserDetails";
            ResumeLayout(false);
        }

        #endregion

        private UserControles.Users.ucUserDetails ucUserDetails1;
    }
}