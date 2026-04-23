namespace Agriculture_System_V1.UserControles.Products
{
    partial class ucProductDetails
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
            label3 = new Label();
            pictureBox1 = new PictureBox();
            lblProductId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblName = new Label();
            lblUnit = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 193);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 24;
            label3.Text = "Unit : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__6_;
            pictureBox1.Location = new Point(56, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(233, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            // 
            // lblProductId
            // 
            lblProductId.AutoSize = true;
            lblProductId.Location = new Point(106, 135);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(30, 15);
            lblProductId.TabIndex = 21;
            lblProductId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 135);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 20;
            label2.Text = "Product Id  : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 164);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 19;
            label1.Text = "Name : ";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(106, 164);
            lblName.Name = "lblName";
            lblName.Size = new Size(30, 15);
            lblName.TabIndex = 25;
            lblName.Text = "[???]";
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Location = new Point(106, 193);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(30, 15);
            lblUnit.TabIndex = 26;
            lblUnit.Text = "[???]";
            // 
            // ucProductDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblUnit);
            Controls.Add(lblName);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(lblProductId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucProductDetails";
            Size = new Size(352, 256);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private PictureBox pictureBox1;
        private Label lblProductId;
        private Label label2;
        private Label label1;
        private Label lblName;
        private Label lblUnit;
    }
}
