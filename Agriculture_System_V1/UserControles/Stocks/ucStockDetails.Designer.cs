namespace Agriculture_System_V1.UserControles.Stocks
{
    partial class ucStockDetails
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
            lblFarmName = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            lblProductName = new Label();
            label2 = new Label();
            lblQuantityOnHand = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 198);
            label1.Name = "label1";
            label1.Size = new Size(116, 15);
            label1.TabIndex = 48;
            label1.Text = "Quantity On Hand  : ";
            // 
            // lblFarmName
            // 
            lblFarmName.AutoSize = true;
            lblFarmName.Location = new Point(120, 171);
            lblFarmName.Name = "lblFarmName";
            lblFarmName.Size = new Size(30, 15);
            lblFarmName.TabIndex = 44;
            lblFarmName.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 171);
            label5.Name = "label5";
            label5.Size = new Size(78, 15);
            label5.TabIndex = 43;
            label5.Text = "Farm Name : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__13_;
            pictureBox1.Location = new Point(89, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 42;
            pictureBox1.TabStop = false;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(120, 147);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(30, 15);
            lblProductName.TabIndex = 41;
            lblProductName.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 147);
            label2.Name = "label2";
            label2.Size = new Size(96, 15);
            label2.TabIndex = 40;
            label2.Text = "Product Name  : ";
            // 
            // lblQuantityOnHand
            // 
            lblQuantityOnHand.AutoSize = true;
            lblQuantityOnHand.Location = new Point(160, 198);
            lblQuantityOnHand.Name = "lblQuantityOnHand";
            lblQuantityOnHand.Size = new Size(30, 15);
            lblQuantityOnHand.TabIndex = 49;
            lblQuantityOnHand.Text = "[???]";
            // 
            // ucStockDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblQuantityOnHand);
            Controls.Add(label1);
            Controls.Add(lblFarmName);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(lblProductName);
            Controls.Add(label2);
            Name = "ucStockDetails";
            Size = new Size(366, 258);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblFarmName;
        private Label label5;
        private PictureBox pictureBox1;
        private Label lblProductName;
        private Label label2;
        private Label lblQuantityOnHand;
    }
}
