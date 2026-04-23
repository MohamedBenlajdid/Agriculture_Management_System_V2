namespace Agriculture_System_V1.UserControles.Stocks
{
    partial class ucStock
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
            linkSelectFarm = new LinkLabel();
            lblFarmId = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            lblProductId = new Label();
            label2 = new Label();
            linkSelectProduct = new LinkLabel();
            nudQuantityOnHand = new NumericUpDown();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantityOnHand).BeginInit();
            SuspendLayout();
            // 
            // linkSelectFarm
            // 
            linkSelectFarm.AutoSize = true;
            linkSelectFarm.Location = new Point(192, 171);
            linkSelectFarm.Name = "linkSelectFarm";
            linkSelectFarm.Size = new Size(147, 15);
            linkSelectFarm.TabIndex = 36;
            linkSelectFarm.TabStop = true;
            linkSelectFarm.Text = "Click Here To Select Farm. ";
            linkSelectFarm.LinkClicked += linkSelectFarm_LinkClicked;
            // 
            // lblFarmId
            // 
            lblFarmId.AutoSize = true;
            lblFarmId.Location = new Point(102, 171);
            lblFarmId.Name = "lblFarmId";
            lblFarmId.Size = new Size(30, 15);
            lblFarmId.TabIndex = 35;
            lblFarmId.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 171);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 34;
            label5.Text = "Farm Id : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__13_;
            pictureBox1.Location = new Point(85, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 30;
            pictureBox1.TabStop = false;
            // 
            // lblProductId
            // 
            lblProductId.AutoSize = true;
            lblProductId.Location = new Point(102, 147);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(30, 15);
            lblProductId.TabIndex = 29;
            lblProductId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 147);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 28;
            label2.Text = "Product Id : ";
            // 
            // linkSelectProduct
            // 
            linkSelectProduct.AutoSize = true;
            linkSelectProduct.Location = new Point(192, 147);
            linkSelectProduct.Name = "linkSelectProduct";
            linkSelectProduct.Size = new Size(159, 15);
            linkSelectProduct.TabIndex = 37;
            linkSelectProduct.TabStop = true;
            linkSelectProduct.Text = "Click Here To Select Product.";
            linkSelectProduct.LinkClicked += linkSelectProduct_LinkClicked;
            // 
            // nudQuantityOnHand
            // 
            nudQuantityOnHand.Location = new Point(152, 204);
            nudQuantityOnHand.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudQuantityOnHand.Name = "nudQuantityOnHand";
            nudQuantityOnHand.Size = new Size(126, 23);
            nudQuantityOnHand.TabIndex = 38;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 206);
            label1.Name = "label1";
            label1.Size = new Size(116, 15);
            label1.TabIndex = 39;
            label1.Text = "Quantity On Hand  : ";
            // 
            // ucStock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(nudQuantityOnHand);
            Controls.Add(linkSelectProduct);
            Controls.Add(linkSelectFarm);
            Controls.Add(lblFarmId);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(lblProductId);
            Controls.Add(label2);
            Name = "ucStock";
            Size = new Size(370, 274);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantityOnHand).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel linkSelectFarm;
        private Label lblFarmId;
        private Label label5;
        private PictureBox pictureBox1;
        private Label lblProductId;
        private Label label2;
        private LinkLabel linkSelectProduct;
        private NumericUpDown nudQuantityOnHand;
        private Label label1;
    }
}
