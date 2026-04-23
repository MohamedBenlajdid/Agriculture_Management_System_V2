namespace Agriculture_System_V1.UserControles.SalesOrderItem
{
    partial class ucSalesOrderItemDetails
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
            lblSalesOrderItemId = new Label();
            label6 = new Label();
            lblProductName = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            lblSalesOrderId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblQuantity = new Label();
            lblUnitPrice = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 275);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 83;
            label4.Text = "Unit Price : ";
            // 
            // lblSalesOrderItemId
            // 
            lblSalesOrderItemId.AutoSize = true;
            lblSalesOrderItemId.Location = new Point(131, 151);
            lblSalesOrderItemId.Name = "lblSalesOrderItemId";
            lblSalesOrderItemId.Size = new Size(30, 15);
            lblSalesOrderItemId.TabIndex = 81;
            lblSalesOrderItemId.Text = "[???]";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 151);
            label6.Name = "label6";
            label6.Size = new Size(115, 15);
            label6.TabIndex = 80;
            label6.Text = "Sales Order Item Id : ";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(131, 200);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(30, 15);
            lblProductName.TabIndex = 78;
            lblProductName.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 200);
            label5.Name = "label5";
            label5.Size = new Size(93, 15);
            label5.TabIndex = 77;
            label5.Text = "Product Name : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__19_;
            pictureBox1.Location = new Point(107, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 76;
            pictureBox1.TabStop = false;
            // 
            // lblSalesOrderId
            // 
            lblSalesOrderId.AutoSize = true;
            lblSalesOrderId.Location = new Point(131, 176);
            lblSalesOrderId.Name = "lblSalesOrderId";
            lblSalesOrderId.Size = new Size(30, 15);
            lblSalesOrderId.TabIndex = 75;
            lblSalesOrderId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 176);
            label2.Name = "label2";
            label2.Size = new Size(88, 15);
            label2.TabIndex = 74;
            label2.Text = "Sales Order Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 238);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 73;
            label1.Text = "Quantity : ";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(131, 238);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(30, 15);
            lblQuantity.TabIndex = 84;
            lblQuantity.Text = "[???]";
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Location = new Point(131, 275);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(30, 15);
            lblUnitPrice.TabIndex = 85;
            lblUnitPrice.Text = "[???]";
            // 
            // ucSalesOrderItemDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblUnitPrice);
            Controls.Add(lblQuantity);
            Controls.Add(label4);
            Controls.Add(lblSalesOrderItemId);
            Controls.Add(label6);
            Controls.Add(lblProductName);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(lblSalesOrderId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucSalesOrderItemDetails";
            Size = new Size(415, 338);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label lblSalesOrderItemId;
        private Label label6;
        private Label lblProductName;
        private Label label5;
        private PictureBox pictureBox1;
        private Label lblSalesOrderId;
        private Label label2;
        private Label label1;
        private Label lblQuantity;
        private Label lblUnitPrice;
    }
}
