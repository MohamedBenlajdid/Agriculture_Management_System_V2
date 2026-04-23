namespace Agriculture_System_V1.UserControles.Products
{
    partial class ucProduct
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
            txtName = new TextBox();
            pictureBox1 = new PictureBox();
            lblProductId = new Label();
            label2 = new Label();
            label1 = new Label();
            txtUnit = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(93, 158);
            txtName.Name = "txtName";
            txtName.Size = new Size(215, 23);
            txtName.TabIndex = 16;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__6_;
            pictureBox1.Location = new Point(60, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(233, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // lblProductId
            // 
            lblProductId.AutoSize = true;
            lblProductId.Location = new Point(110, 132);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(30, 15);
            lblProductId.TabIndex = 14;
            lblProductId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 132);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 13;
            label2.Text = "Product Id  : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 161);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 12;
            label1.Text = "Name : ";
            // 
            // txtUnit
            // 
            txtUnit.Location = new Point(93, 187);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(215, 23);
            txtUnit.TabIndex = 18;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 190);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 17;
            label3.Text = "Unit : ";
            // 
            // ucProduct
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtUnit);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(pictureBox1);
            Controls.Add(lblProductId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucProduct";
            Size = new Size(347, 252);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private PictureBox pictureBox1;
        private Label lblProductId;
        private Label label2;
        private Label label1;
        private TextBox txtUnit;
        private Label label3;
    }
}
