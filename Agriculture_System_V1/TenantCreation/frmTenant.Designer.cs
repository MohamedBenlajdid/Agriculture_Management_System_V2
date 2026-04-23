namespace Agriculture_System_V1.TenantCreation
{
    partial class frmTenant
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
            ucTenant1 = new Agriculture_System_V1.UserControles.Tenants.ucTenant();
            btnSave = new Button();
            btnNew = new Button();
            SuspendLayout();
            // 
            // ucTenant1
            // 
            ucTenant1.Location = new Point(12, -1);
            ucTenant1.Name = "ucTenant1";
            ucTenant1.Size = new Size(335, 222);
            ucTenant1.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(313, 227);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(55, 33);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(252, 227);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 2;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // frmTenant
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(369, 261);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            Controls.Add(ucTenant1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmTenant";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmTenant";
            ResumeLayout(false);
        }

        #endregion

        private UserControles.Tenants.ucTenant ucTenant1;
        private Button btnSave;
        private Button btnNew;
    }
}