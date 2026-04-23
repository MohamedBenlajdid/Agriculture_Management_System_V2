namespace Agriculture_System_V1.UserControles.SalesOrderItem
{
    partial class ucSalesOrderItem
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
            label4 = new Label();
            linkSelectSalesOrder = new LinkLabel();
            lblSalesOrderItemId = new Label();
            label6 = new Label();
            linkSelectProduct = new LinkLabel();
            lblProductId = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            lblSalesOrderId = new Label();
            label2 = new Label();
            label1 = new Label();
            nudQuantity = new NumericUpDown();
            nudUnitPrice = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudUnitPrice).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 275);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 70;
            label4.Text = "Unit Price : ";
            // 
            // linkSelectSalesOrder
            // 
            linkSelectSalesOrder.AutoSize = true;
            linkSelectSalesOrder.Location = new Point(227, 176);
            linkSelectSalesOrder.Name = "linkSelectSalesOrder";
            linkSelectSalesOrder.Size = new Size(173, 15);
            linkSelectSalesOrder.TabIndex = 68;
            linkSelectSalesOrder.TabStop = true;
            linkSelectSalesOrder.Text = "Click Here To Select Sales Order";
            linkSelectSalesOrder.LinkClicked += linkSelectSalesOrder_LinkClicked;
            // 
            // lblSalesOrderItemId
            // 
            lblSalesOrderItemId.AutoSize = true;
            lblSalesOrderItemId.Location = new Point(135, 151);
            lblSalesOrderItemId.Name = "lblSalesOrderItemId";
            lblSalesOrderItemId.Size = new Size(30, 15);
            lblSalesOrderItemId.TabIndex = 67;
            lblSalesOrderItemId.Text = "[???]";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 151);
            label6.Name = "label6";
            label6.Size = new Size(115, 15);
            label6.TabIndex = 66;
            label6.Text = "Sales Order Item Id : ";
            // 
            // linkSelectProduct
            // 
            linkSelectProduct.AutoSize = true;
            linkSelectProduct.Location = new Point(227, 200);
            linkSelectProduct.Name = "linkSelectProduct";
            linkSelectProduct.Size = new Size(156, 15);
            linkSelectProduct.TabIndex = 65;
            linkSelectProduct.TabStop = true;
            linkSelectProduct.Text = "Click Here To Select Product\r\n";
            linkSelectProduct.LinkClicked += linkSelectProduct_LinkClicked;
            // 
            // lblProductId
            // 
            lblProductId.AutoSize = true;
            lblProductId.Location = new Point(135, 200);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(30, 15);
            lblProductId.TabIndex = 64;
            lblProductId.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 200);
            label5.Name = "label5";
            label5.Size = new Size(71, 15);
            label5.TabIndex = 63;
            label5.Text = "Product Id : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__19_;
            pictureBox1.Location = new Point(111, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 62;
            pictureBox1.TabStop = false;
            // 
            // lblSalesOrderId
            // 
            lblSalesOrderId.AutoSize = true;
            lblSalesOrderId.Location = new Point(135, 176);
            lblSalesOrderId.Name = "lblSalesOrderId";
            lblSalesOrderId.Size = new Size(30, 15);
            lblSalesOrderId.TabIndex = 61;
            lblSalesOrderId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 176);
            label2.Name = "label2";
            label2.Size = new Size(88, 15);
            label2.TabIndex = 60;
            label2.Text = "Sales Order Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 238);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 59;
            label1.Text = "Quantity : ";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(101, 236);
            nudQuantity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(172, 23);
            nudQuantity.TabIndex = 71;
            // 
            // nudUnitPrice
            // 
            nudUnitPrice.Location = new Point(101, 267);
            nudUnitPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudUnitPrice.Name = "nudUnitPrice";
            nudUnitPrice.Size = new Size(172, 23);
            nudUnitPrice.TabIndex = 72;
            // 
            // ucSalesOrderItem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(nudUnitPrice);
            Controls.Add(nudQuantity);
            Controls.Add(label4);
            Controls.Add(linkSelectSalesOrder);
            Controls.Add(lblSalesOrderItemId);
            Controls.Add(label6);
            Controls.Add(linkSelectProduct);
            Controls.Add(lblProductId);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(lblSalesOrderId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucSalesOrderItem";
            Size = new Size(415, 331);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudUnitPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label4;
        private LinkLabel linkSelectSalesOrder;
        private Label lblSalesOrderItemId;
        private Label label6;
        private LinkLabel linkSelectProduct;
        private Label lblProductId;
        private Label label5;
        private PictureBox pictureBox1;
        private Label lblSalesOrderId;
        private Label label2;
        private Label label1;
        private NumericUpDown nudQuantity;
        private NumericUpDown nudUnitPrice;
    }
}
