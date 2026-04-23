namespace Agriculture_System_V1.UserControles.Customers
{
    partial class ucCustomerDetails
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
            lblCustomerId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblName = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__21_;
            pictureBox1.Location = new Point(93, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(170, 104);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 27;
            pictureBox1.TabStop = false;
            // 
            // lblCustomerId
            // 
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(140, 132);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(30, 15);
            lblCustomerId.TabIndex = 26;
            lblCustomerId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 132);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 25;
            label2.Text = "Customer Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 161);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 24;
            label1.Text = "Name : ";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(140, 161);
            lblName.Name = "lblName";
            lblName.Size = new Size(30, 15);
            lblName.TabIndex = 28;
            lblName.Text = "[???]";
            // 
            // ucCustomerDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblName);
            Controls.Add(pictureBox1);
            Controls.Add(lblCustomerId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucCustomerDetails";
            Size = new Size(357, 207);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblCustomerId;
        private Label label2;
        private Label label1;
        private Label lblName;
    }
}
