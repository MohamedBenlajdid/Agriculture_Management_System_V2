namespace Agriculture_System_V1.UserControles.SalesOrder
{
    partial class ucSalesOrder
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
            cbStatusId = new ComboBox();
            label4 = new Label();
            dtpOrderDate = new DateTimePicker();
            linkSelectCustomer = new LinkLabel();
            lblSalesOrderId = new Label();
            label6 = new Label();
            linkSelectFarm = new LinkLabel();
            lblFarmId = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            lblCustomerId = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // cbStatusId
            // 
            cbStatusId.FormattingEnabled = true;
            cbStatusId.Location = new Point(96, 267);
            cbStatusId.Name = "cbStatusId";
            cbStatusId.Size = new Size(200, 23);
            cbStatusId.TabIndex = 58;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 275);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 57;
            label4.Text = "Status : ";
            // 
            // dtpOrderDate
            // 
            dtpOrderDate.Format = DateTimePickerFormat.Short;
            dtpOrderDate.Location = new Point(96, 232);
            dtpOrderDate.Name = "dtpOrderDate";
            dtpOrderDate.Size = new Size(200, 23);
            dtpOrderDate.TabIndex = 55;
            // 
            // linkSelectCustomer
            // 
            linkSelectCustomer.AutoSize = true;
            linkSelectCustomer.Location = new Point(188, 176);
            linkSelectCustomer.Name = "linkSelectCustomer";
            linkSelectCustomer.Size = new Size(166, 15);
            linkSelectCustomer.TabIndex = 54;
            linkSelectCustomer.TabStop = true;
            linkSelectCustomer.Text = "Click Here To Select Customer\r\n";
            linkSelectCustomer.LinkClicked += linkSelectCustomer_LinkClicked;
            // 
            // lblSalesOrderId
            // 
            lblSalesOrderId.AutoSize = true;
            lblSalesOrderId.Location = new Point(116, 151);
            lblSalesOrderId.Name = "lblSalesOrderId";
            lblSalesOrderId.Size = new Size(30, 15);
            lblSalesOrderId.TabIndex = 53;
            lblSalesOrderId.Text = "[???]";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 151);
            label6.Name = "label6";
            label6.Size = new Size(88, 15);
            label6.TabIndex = 52;
            label6.Text = "Sales Order Id : ";
            // 
            // linkSelectFarm
            // 
            linkSelectFarm.AutoSize = true;
            linkSelectFarm.Location = new Point(188, 200);
            linkSelectFarm.Name = "linkSelectFarm";
            linkSelectFarm.Size = new Size(141, 15);
            linkSelectFarm.TabIndex = 51;
            linkSelectFarm.TabStop = true;
            linkSelectFarm.Text = "Click Here To Select Farm\r\n";
            linkSelectFarm.LinkClicked += linkSelectFarm_LinkClicked;
            // 
            // lblFarmId
            // 
            lblFarmId.AutoSize = true;
            lblFarmId.Location = new Point(98, 200);
            lblFarmId.Name = "lblFarmId";
            lblFarmId.Size = new Size(30, 15);
            lblFarmId.TabIndex = 50;
            lblFarmId.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 200);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 49;
            label5.Text = "Farm Id : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__18_;
            pictureBox1.Location = new Point(87, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 47;
            pictureBox1.TabStop = false;
            // 
            // lblCustomerId
            // 
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(98, 176);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(30, 15);
            lblCustomerId.TabIndex = 46;
            lblCustomerId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 176);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 45;
            label2.Text = "Customer Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 238);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 44;
            label1.Text = "Order Date : ";
            // 
            // ucSalesOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cbStatusId);
            Controls.Add(label4);
            Controls.Add(dtpOrderDate);
            Controls.Add(linkSelectCustomer);
            Controls.Add(lblSalesOrderId);
            Controls.Add(label6);
            Controls.Add(linkSelectFarm);
            Controls.Add(lblFarmId);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(lblCustomerId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucSalesOrder";
            Size = new Size(366, 325);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbStatusId;
        private Label label4;
        private DateTimePicker dtpEndDate;
        private DateTimePicker dtpOrderDate;
        private LinkLabel linkSelectCustomer;
        private Label lblSalesOrderId;
        private Label label6;
        private LinkLabel linkSelectFarm;
        private Label lblFarmId;
        private Label label5;
        private Label label3;
        private PictureBox pictureBox1;
        private Label lblCustomerId;
        private Label label2;
        private Label label1;
    }
}
