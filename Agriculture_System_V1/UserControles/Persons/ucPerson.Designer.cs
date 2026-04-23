namespace Agriculture_System_V1.UserControles.ucPerson
{
    partial class ucPerson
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
            label1 = new Label();
            txtFirstName = new TextBox();
            label2 = new Label();
            txtLastName = new TextBox();
            label4 = new Label();
            txtPhone = new TextBox();
            label3 = new Label();
            txtEmail = new TextBox();
            label6 = new Label();
            gbPersonalInfos = new GroupBox();
            cbCountries = new Agriculture_System_V1.CustomControles.cbCountries();
            gbPersonalInfos.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 64);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 0;
            label1.Text = "First Name : ";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(106, 61);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(195, 23);
            txtFirstName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 102);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 2;
            label2.Text = "Last Name : ";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(106, 99);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(195, 23);
            txtLastName.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 141);
            label4.Name = "label4";
            label4.Size = new Size(50, 15);
            label4.TabIndex = 4;
            label4.Text = "Phone : ";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(106, 138);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(195, 23);
            txtPhone.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 179);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 6;
            label3.Text = "Email : ";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(106, 176);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(195, 23);
            txtEmail.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(27, 216);
            label6.Name = "label6";
            label6.Size = new Size(59, 15);
            label6.TabIndex = 8;
            label6.Text = "Country : ";
            // 
            // gbPersonalInfos
            // 
            gbPersonalInfos.Controls.Add(cbCountries);
            gbPersonalInfos.Controls.Add(label6);
            gbPersonalInfos.Controls.Add(txtEmail);
            gbPersonalInfos.Controls.Add(label3);
            gbPersonalInfos.Controls.Add(txtPhone);
            gbPersonalInfos.Controls.Add(label4);
            gbPersonalInfos.Controls.Add(txtLastName);
            gbPersonalInfos.Controls.Add(label2);
            gbPersonalInfos.Controls.Add(txtFirstName);
            gbPersonalInfos.Controls.Add(label1);
            gbPersonalInfos.Location = new Point(3, 3);
            gbPersonalInfos.Name = "gbPersonalInfos";
            gbPersonalInfos.Size = new Size(430, 282);
            gbPersonalInfos.TabIndex = 0;
            gbPersonalInfos.TabStop = false;
            gbPersonalInfos.Text = "Personal Infos : ";
            // 
            // cbCountries
            // 
            cbCountries.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCountries.FormattingEnabled = true;
            cbCountries.Location = new Point(106, 213);
            cbCountries.Name = "cbCountries";
            cbCountries.Size = new Size(195, 23);
            cbCountries.TabIndex = 9;
            // 
            // ucPerson
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gbPersonalInfos);
            Name = "ucPerson";
            Size = new Size(443, 296);
            gbPersonalInfos.ResumeLayout(false);
            gbPersonalInfos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txtFirstName;
        private Label label2;
        private TextBox txtLastName;
        private Label label4;
        private TextBox txtPhone;
        private Label label3;
        private TextBox txtEmail;
        private Label label6;
        private GroupBox gbPersonalInfos;
        private CustomControles.cbCountries cbCountries;
    }
}
