namespace Agriculture_System_V1.UserControles.Invoices
{
    partial class ucInvoiceDetails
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
            lblSalesOrderId = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            lblInvoiceId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblStatus = new Label();
            lblTotalAmount = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 253);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 50;
            label3.Text = "Status : ";
            // 
            // lblSalesOrderId
            // 
            lblSalesOrderId.AutoSize = true;
            lblSalesOrderId.Location = new Point(142, 179);
            lblSalesOrderId.Name = "lblSalesOrderId";
            lblSalesOrderId.Size = new Size(30, 15);
            lblSalesOrderId.TabIndex = 48;
            lblSalesOrderId.Text = "[???]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 179);
            label4.Name = "label4";
            label4.Size = new Size(88, 15);
            label4.TabIndex = 47;
            label4.Text = "Sales Order Id  :";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__20_;
            pictureBox1.Location = new Point(79, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 46;
            pictureBox1.TabStop = false;
            // 
            // lblInvoiceId
            // 
            lblInvoiceId.AutoSize = true;
            lblInvoiceId.Location = new Point(142, 152);
            lblInvoiceId.Name = "lblInvoiceId";
            lblInvoiceId.Size = new Size(30, 15);
            lblInvoiceId.TabIndex = 45;
            lblInvoiceId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 152);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 44;
            label2.Text = "Invoice Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 213);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 43;
            label1.Text = "Total Amount : ";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(142, 253);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(30, 15);
            lblStatus.TabIndex = 52;
            lblStatus.Text = "[???]";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(142, 213);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(30, 15);
            lblTotalAmount.TabIndex = 51;
            lblTotalAmount.Text = "[???]";
            // 
            // ucInvoiceDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblStatus);
            Controls.Add(lblTotalAmount);
            Controls.Add(label3);
            Controls.Add(lblSalesOrderId);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(lblInvoiceId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucInvoiceDetails";
            Size = new Size(346, 327);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Label lblSalesOrderId;
        private Label label4;
        private PictureBox pictureBox1;
        private Label lblInvoiceId;
        private Label label2;
        private Label label1;
        private Label lblStatus;
        private Label lblTotalAmount;
    }
}
