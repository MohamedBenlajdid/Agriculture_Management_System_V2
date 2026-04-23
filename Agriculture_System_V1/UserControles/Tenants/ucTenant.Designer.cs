namespace Agriculture_System_V1.UserControles.Tenants
{
    partial class ucTenant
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
            pictureBox1 = new PictureBox();
            lblTenantId = new Label();
            label2 = new Label();
            label1 = new Label();
            txtTenantName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__5_;
            pictureBox1.Location = new Point(92, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(162, 91);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // lblTenantId
            // 
            lblTenantId.AutoSize = true;
            lblTenantId.Location = new Point(109, 142);
            lblTenantId.Name = "lblTenantId";
            lblTenantId.Size = new Size(30, 15);
            lblTenantId.TabIndex = 8;
            lblTenantId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 142);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 7;
            label2.Text = "Tenant Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 171);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 6;
            label1.Text = "Name : ";
            // 
            // txtTenantName
            // 
            txtTenantName.Location = new Point(92, 168);
            txtTenantName.Name = "txtTenantName";
            txtTenantName.Size = new Size(215, 23);
            txtTenantName.TabIndex = 11;
            // 
            // ucTenant
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtTenantName);
            Controls.Add(pictureBox1);
            Controls.Add(lblTenantId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucTenant";
            Size = new Size(335, 222);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblTenantId;
        private Label label2;
        private Label label1;
        private TextBox txtTenantName;
    }
}
