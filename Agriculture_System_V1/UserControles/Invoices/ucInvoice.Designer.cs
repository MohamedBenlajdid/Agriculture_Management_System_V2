namespace Agriculture_System_V1.UserControles.Invoices
{
    partial class ucInvoice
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
            linkSelectSalesOrder = new LinkLabel();
            label3 = new Label();
            nudTotalAmount = new NumericUpDown();
            lblSalesOrderId = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            lblInvoiceId = new Label();
            label2 = new Label();
            label1 = new Label();
            cbStatusId = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)nudTotalAmount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // linkSelectSalesOrder
            // 
            linkSelectSalesOrder.AutoSize = true;
            linkSelectSalesOrder.Location = new Point(167, 179);
            linkSelectSalesOrder.Name = "linkSelectSalesOrder";
            linkSelectSalesOrder.Size = new Size(173, 15);
            linkSelectSalesOrder.TabIndex = 41;
            linkSelectSalesOrder.TabStop = true;
            linkSelectSalesOrder.Text = "Click Here To Select Sales Order";
            linkSelectSalesOrder.LinkClicked += linkSelectSalesOrder_LinkClicked;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 253);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 37;
            label3.Text = "Status : ";
            // 
            // nudTotalAmount
            // 
            nudTotalAmount.Location = new Point(120, 209);
            nudTotalAmount.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudTotalAmount.Name = "nudTotalAmount";
            nudTotalAmount.Size = new Size(85, 23);
            nudTotalAmount.TabIndex = 36;
            // 
            // lblSalesOrderId
            // 
            lblSalesOrderId.AutoSize = true;
            lblSalesOrderId.Location = new Point(120, 179);
            lblSalesOrderId.Name = "lblSalesOrderId";
            lblSalesOrderId.Size = new Size(30, 15);
            lblSalesOrderId.TabIndex = 35;
            lblSalesOrderId.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 179);
            label4.Name = "label4";
            label4.Size = new Size(88, 15);
            label4.TabIndex = 34;
            label4.Text = "Sales Order Id  :";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__20_;
            pictureBox1.Location = new Point(91, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 33;
            pictureBox1.TabStop = false;
            // 
            // lblInvoiceId
            // 
            lblInvoiceId.AutoSize = true;
            lblInvoiceId.Location = new Point(120, 152);
            lblInvoiceId.Name = "lblInvoiceId";
            lblInvoiceId.Size = new Size(30, 15);
            lblInvoiceId.TabIndex = 32;
            lblInvoiceId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 152);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 31;
            label2.Text = "Invoice Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 213);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 30;
            label1.Text = "Total Amount : ";
            // 
            // cbStatusId
            // 
            cbStatusId.FormattingEnabled = true;
            cbStatusId.Location = new Point(119, 245);
            cbStatusId.Name = "cbStatusId";
            cbStatusId.Size = new Size(121, 23);
            cbStatusId.TabIndex = 42;
            // 
            // ucInvoice
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cbStatusId);
            Controls.Add(linkSelectSalesOrder);
            Controls.Add(label3);
            Controls.Add(nudTotalAmount);
            Controls.Add(lblSalesOrderId);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(lblInvoiceId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucInvoice";
            Size = new Size(360, 305);
            ((System.ComponentModel.ISupportInitialize)nudTotalAmount).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel linkSelectSalesOrder;
        private Label label3;
        private NumericUpDown nudTotalAmount;
        private Label lblSalesOrderId;
        private Label label4;
        private PictureBox pictureBox1;
        private Label lblInvoiceId;
        private Label label2;
        private Label label1;
        private ComboBox cbStatusId;
    }
}
