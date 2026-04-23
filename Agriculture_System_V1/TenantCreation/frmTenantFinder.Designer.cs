namespace Agriculture_System_V1.TenantCreation
{
    partial class frmTenantFinder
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
            groupBox1 = new GroupBox();
            txtFilterValue = new TextBox();
            label2 = new Label();
            cbFilterBy = new ComboBox();
            label1 = new Label();
            ucTenantDetails1 = new Agriculture_System_V1.UserControles.Tenants.ucTenantDetails();
            btnSave = new Button();
            btnSelect = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(txtFilterValue);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cbFilterBy);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(453, 52);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filter Box :";
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(244, 18);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(143, 23);
            txtFilterValue.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(194, 21);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 2;
            label2.Text = "Value : ";
            // 
            // cbFilterBy
            // 
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Location = new Point(73, 18);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(106, 23);
            cbFilterBy.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 21);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 0;
            label1.Text = "Filter By : ";
            // 
            // ucTenantDetails1
            // 
            ucTenantDetails1.Location = new Point(46, 60);
            ucTenantDetails1.Name = "ucTenantDetails1";
            ucTenantDetails1.Size = new Size(376, 227);
            ucTenantDetails1.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(406, 18);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(45, 23);
            btnSave.TabIndex = 4;
            btnSave.Text = "Find";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSearch_Click;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(418, 264);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(55, 23);
            btnSelect.TabIndex = 5;
            btnSelect.Text = "Select";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // frmTenantFinder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(477, 290);
            Controls.Add(btnSelect);
            Controls.Add(ucTenantDetails1);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmTenantFinder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmTenantFinder";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtFilterValue;
        private Label label2;
        private ComboBox cbFilterBy;
        private Label label1;
        private UserControles.Tenants.ucTenantDetails ucTenantDetails1;
        private Button btnSave;
        private Button btnSelect;
    }
}