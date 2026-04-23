namespace Agriculture_System_V1.UserControles.Users
{
    partial class ucUser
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
            gbUserInfos = new GroupBox();
            lblPersonId = new Label();
            label4 = new Label();
            txtPasswordConfirme = new TextBox();
            label3 = new Label();
            txtPassword = new TextBox();
            label2 = new Label();
            txtUsername = new TextBox();
            label1 = new Label();
            lblTenantId = new Label();
            label6 = new Label();
            linkSelectTenant = new LinkLabel();
            linkNewTenant = new LinkLabel();
            gbUserInfos.SuspendLayout();
            SuspendLayout();
            // 
            // gbUserInfos
            // 
            gbUserInfos.Controls.Add(linkNewTenant);
            gbUserInfos.Controls.Add(linkSelectTenant);
            gbUserInfos.Controls.Add(lblTenantId);
            gbUserInfos.Controls.Add(label6);
            gbUserInfos.Controls.Add(lblPersonId);
            gbUserInfos.Controls.Add(label4);
            gbUserInfos.Controls.Add(txtPasswordConfirme);
            gbUserInfos.Controls.Add(label3);
            gbUserInfos.Controls.Add(txtPassword);
            gbUserInfos.Controls.Add(label2);
            gbUserInfos.Controls.Add(txtUsername);
            gbUserInfos.Controls.Add(label1);
            gbUserInfos.Location = new Point(3, 3);
            gbUserInfos.Name = "gbUserInfos";
            gbUserInfos.Size = new Size(432, 138);
            gbUserInfos.TabIndex = 1;
            gbUserInfos.TabStop = false;
            gbUserInfos.Text = "User Infos : ";
            // 
            // lblPersonId
            // 
            lblPersonId.AutoSize = true;
            lblPersonId.Location = new Point(370, 0);
            lblPersonId.Name = "lblPersonId";
            lblPersonId.Size = new Size(30, 15);
            lblPersonId.TabIndex = 7;
            lblPersonId.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(308, 0);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 6;
            label4.Text = "Person Id :";
            // 
            // txtPasswordConfirme
            // 
            txtPasswordConfirme.Location = new Point(109, 99);
            txtPasswordConfirme.Name = "txtPasswordConfirme";
            txtPasswordConfirme.Size = new Size(195, 23);
            txtPasswordConfirme.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 102);
            label3.Name = "label3";
            label3.Size = new Size(92, 15);
            label3.TabIndex = 4;
            label3.Text = "Confirme Pass : ";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(109, 70);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(195, 23);
            txtPassword.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 73);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 2;
            label2.Text = "Password :";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(109, 41);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(195, 23);
            txtUsername.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 44);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 0;
            label1.Text = "Username : ";
            // 
            // lblTenantId
            // 
            lblTenantId.AutoSize = true;
            lblTenantId.Location = new Point(370, 19);
            lblTenantId.Name = "lblTenantId";
            lblTenantId.Size = new Size(30, 15);
            lblTenantId.TabIndex = 9;
            lblTenantId.Text = "[???]";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(308, 19);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 8;
            label6.Text = "Tenant Id :";
            // 
            // linkSelectTenant
            // 
            linkSelectTenant.AutoSize = true;
            linkSelectTenant.Location = new Point(109, 19);
            linkSelectTenant.Name = "linkSelectTenant";
            linkSelectTenant.Size = new Size(77, 15);
            linkSelectTenant.TabIndex = 10;
            linkSelectTenant.TabStop = true;
            linkSelectTenant.Text = "Select Tenant";
            linkSelectTenant.LinkClicked += linkSelectTenant_LinkClicked;
            // 
            // linkNewTenant
            // 
            linkNewTenant.AutoSize = true;
            linkNewTenant.Location = new Point(336, 120);
            linkNewTenant.Name = "linkNewTenant";
            linkNewTenant.Size = new Size(90, 15);
            linkNewTenant.TabIndex = 11;
            linkNewTenant.TabStop = true;
            linkNewTenant.Text = "I'm New Tenant";
            linkNewTenant.LinkClicked += linkNewTenant_LinkClicked;
            // 
            // ucUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gbUserInfos);
            Name = "ucUser";
            Size = new Size(449, 146);
            gbUserInfos.ResumeLayout(false);
            gbUserInfos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox gbUserInfos;
        private TextBox txtPasswordConfirme;
        private Label label3;
        private TextBox txtPassword;
        private Label label2;
        private TextBox txtUsername;
        private Label label1;
        private Label lblPersonId;
        private Label label4;
        private LinkLabel linkSelectTenant;
        private Label lblTenantId;
        private Label label6;
        private LinkLabel linkNewTenant;
    }
}
