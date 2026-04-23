namespace Agriculture_System_V1.UserControles.SalesOrder
{
    partial class ucSalesOrderDetails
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
            lblSalesOrderId = new Label();
            label6 = new Label();
            lblFarmId = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            lblCustomerId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblStatus = new Label();
            lblOrderDate = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 275);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 70;
            label4.Text = "Status : ";
            // 
            // lblSalesOrderId
            // 
            lblSalesOrderId.AutoSize = true;
            lblSalesOrderId.Location = new Point(118, 151);
            lblSalesOrderId.Name = "lblSalesOrderId";
            lblSalesOrderId.Size = new Size(30, 15);
            lblSalesOrderId.TabIndex = 67;
            lblSalesOrderId.Text = "[???]";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 151);
            label6.Name = "label6";
            label6.Size = new Size(88, 15);
            label6.TabIndex = 66;
            label6.Text = "Sales Order Id : ";
            // 
            // lblFarmId
            // 
            lblFarmId.AutoSize = true;
            lblFarmId.Location = new Point(100, 200);
            lblFarmId.Name = "lblFarmId";
            lblFarmId.Size = new Size(30, 15);
            lblFarmId.TabIndex = 64;
            lblFarmId.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 200);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 63;
            label5.Text = "Farm Id : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__18_;
            pictureBox1.Location = new Point(89, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 62;
            pictureBox1.TabStop = false;
            // 
            // lblCustomerId
            // 
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(100, 176);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(30, 15);
            lblCustomerId.TabIndex = 61;
            lblCustomerId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 176);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 60;
            label2.Text = "Customer Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 238);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 59;
            label1.Text = "Order Date : ";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(100, 275);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(30, 15);
            lblStatus.TabIndex = 72;
            lblStatus.Text = "[???]";
            // 
            // lblOrderDate
            // 
            lblOrderDate.AutoSize = true;
            lblOrderDate.Location = new Point(100, 238);
            lblOrderDate.Name = "lblOrderDate";
            lblOrderDate.Size = new Size(30, 15);
            lblOrderDate.TabIndex = 71;
            lblOrderDate.Text = "[???]";
            // 
            // ucSalesOrderDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblStatus);
            Controls.Add(lblOrderDate);
            Controls.Add(label4);
            Controls.Add(lblSalesOrderId);
            Controls.Add(label6);
            Controls.Add(lblFarmId);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(lblCustomerId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucSalesOrderDetails";
            Size = new Size(390, 329);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label lblSalesOrderId;
        private Label label6;
        private Label lblFarmId;
        private Label label5;
        private PictureBox pictureBox1;
        private Label lblCustomerId;
        private Label label2;
        private Label label1;
        private Label lblStatus;
        private Label lblOrderDate;
    }
}
