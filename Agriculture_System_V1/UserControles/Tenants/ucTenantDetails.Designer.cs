namespace Agriculture_System_V1.UserControles.Tenants
{
    partial class ucTenantDetails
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
            label2 = new Label();
            lblTenantId = new Label();
            lblTenantName = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 179);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 0;
            label1.Text = "Name : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 150);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 2;
            label2.Text = "Tenant Id : ";
            // 
            // lblTenantId
            // 
            lblTenantId.AutoSize = true;
            lblTenantId.Location = new Point(127, 150);
            lblTenantId.Name = "lblTenantId";
            lblTenantId.Size = new Size(30, 15);
            lblTenantId.TabIndex = 3;
            lblTenantId.Text = "[???]";
            // 
            // lblTenantName
            // 
            lblTenantName.AutoSize = true;
            lblTenantName.Location = new Point(127, 179);
            lblTenantName.Name = "lblTenantName";
            lblTenantName.Size = new Size(30, 15);
            lblTenantName.TabIndex = 4;
            lblTenantName.Text = "[???]";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__5_;
            pictureBox1.Location = new Point(110, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(162, 91);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // ucTenantDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pictureBox1);
            Controls.Add(lblTenantName);
            Controls.Add(lblTenantId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucTenantDetails";
            Size = new Size(376, 227);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblTenantId;
        private Label lblTenantName;
        private PictureBox pictureBox1;
    }
}
