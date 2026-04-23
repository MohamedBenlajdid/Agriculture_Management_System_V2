namespace Agriculture_System_V1.UserControles.StockMovements
{
    partial class ucStockMovement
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
            cbMovementTypeId = new ComboBox();
            label4 = new Label();
            linkSelectProduct = new LinkLabel();
            lblStockMovementId = new Label();
            label6 = new Label();
            linkSelectFarm = new LinkLabel();
            lblFarmId = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            lblProductId = new Label();
            label2 = new Label();
            label1 = new Label();
            nudQuantity = new NumericUpDown();
            cbReferenceTypeId = new ComboBox();
            label3 = new Label();
            linkSelectReference = new LinkLabel();
            lblReferenceId = new Label();
            label8 = new Label();
            label9 = new Label();
            dtpMovementDate = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // cbMovementTypeId
            // 
            cbMovementTypeId.FormattingEnabled = true;
            cbMovementTypeId.Location = new Point(136, 235);
            cbMovementTypeId.Name = "cbMovementTypeId";
            cbMovementTypeId.Size = new Size(170, 23);
            cbMovementTypeId.TabIndex = 58;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 238);
            label4.Name = "label4";
            label4.Size = new Size(102, 15);
            label4.TabIndex = 57;
            label4.Text = "Movement Type : ";
            // 
            // linkSelectProduct
            // 
            linkSelectProduct.AutoSize = true;
            linkSelectProduct.Location = new Point(195, 176);
            linkSelectProduct.Name = "linkSelectProduct";
            linkSelectProduct.Size = new Size(156, 15);
            linkSelectProduct.TabIndex = 54;
            linkSelectProduct.TabStop = true;
            linkSelectProduct.Text = "Click Here To Select Product";
            linkSelectProduct.LinkClicked += linkSelectProduct_LinkClicked;
            // 
            // lblStockMovementId
            // 
            lblStockMovementId.AutoSize = true;
            lblStockMovementId.Location = new Point(153, 151);
            lblStockMovementId.Name = "lblStockMovementId";
            lblStockMovementId.Size = new Size(30, 15);
            lblStockMovementId.TabIndex = 53;
            lblStockMovementId.Text = "[???]";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 151);
            label6.Name = "label6";
            label6.Size = new Size(119, 15);
            label6.TabIndex = 52;
            label6.Text = "Stock Movement Id : ";
            // 
            // linkSelectFarm
            // 
            linkSelectFarm.AutoSize = true;
            linkSelectFarm.Location = new Point(195, 200);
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
            lblFarmId.Location = new Point(105, 200);
            lblFarmId.Name = "lblFarmId";
            lblFarmId.Size = new Size(30, 15);
            lblFarmId.TabIndex = 50;
            lblFarmId.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 200);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 49;
            label5.Text = "Farm Id :";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__14_;
            pictureBox1.Location = new Point(94, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 47;
            pictureBox1.TabStop = false;
            // 
            // lblProductId
            // 
            lblProductId.AutoSize = true;
            lblProductId.Location = new Point(105, 176);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(30, 15);
            lblProductId.TabIndex = 46;
            lblProductId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 176);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 45;
            label2.Text = "Product Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 273);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 59;
            label1.Text = "Quantity : ";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(136, 265);
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(120, 23);
            nudQuantity.TabIndex = 60;
            // 
            // cbReferenceTypeId
            // 
            cbReferenceTypeId.FormattingEnabled = true;
            cbReferenceTypeId.Location = new Point(136, 297);
            cbReferenceTypeId.Name = "cbReferenceTypeId";
            cbReferenceTypeId.Size = new Size(170, 23);
            cbReferenceTypeId.TabIndex = 62;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 300);
            label3.Name = "label3";
            label3.Size = new Size(93, 15);
            label3.TabIndex = 61;
            label3.Text = "Reference Type :";
            // 
            // linkSelectReference
            // 
            linkSelectReference.AutoSize = true;
            linkSelectReference.Location = new Point(195, 337);
            linkSelectReference.Name = "linkSelectReference";
            linkSelectReference.Size = new Size(166, 15);
            linkSelectReference.TabIndex = 65;
            linkSelectReference.TabStop = true;
            linkSelectReference.Text = "Click Here To Select Reference";
            linkSelectReference.LinkClicked += linkSelectReference_LinkClicked;
            // 
            // lblReferenceId
            // 
            lblReferenceId.AutoSize = true;
            lblReferenceId.Location = new Point(106, 337);
            lblReferenceId.Name = "lblReferenceId";
            lblReferenceId.Size = new Size(30, 15);
            lblReferenceId.TabIndex = 64;
            lblReferenceId.Text = "[???]";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 337);
            label8.Name = "label8";
            label8.Size = new Size(81, 15);
            label8.TabIndex = 63;
            label8.Text = "Reference Id : ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(17, 368);
            label9.Name = "label9";
            label9.Size = new Size(101, 15);
            label9.TabIndex = 66;
            label9.Text = "Movement Date : ";
            // 
            // dtpMovementDate
            // 
            dtpMovementDate.Format = DateTimePickerFormat.Short;
            dtpMovementDate.Location = new Point(136, 362);
            dtpMovementDate.Name = "dtpMovementDate";
            dtpMovementDate.Size = new Size(170, 23);
            dtpMovementDate.TabIndex = 67;
            // 
            // ucStockMovement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dtpMovementDate);
            Controls.Add(label9);
            Controls.Add(linkSelectReference);
            Controls.Add(lblReferenceId);
            Controls.Add(label8);
            Controls.Add(cbReferenceTypeId);
            Controls.Add(label3);
            Controls.Add(nudQuantity);
            Controls.Add(label1);
            Controls.Add(cbMovementTypeId);
            Controls.Add(label4);
            Controls.Add(linkSelectProduct);
            Controls.Add(lblStockMovementId);
            Controls.Add(label6);
            Controls.Add(linkSelectFarm);
            Controls.Add(lblFarmId);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(lblProductId);
            Controls.Add(label2);
            Name = "ucStockMovement";
            Size = new Size(388, 408);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbMovementTypeId;
        private Label label4;
        private LinkLabel linkSelectProduct;
        private Label lblStockMovementId;
        private Label label6;
        private LinkLabel linkSelectFarm;
        private Label lblFarmId;
        private Label label5;
        private PictureBox pictureBox1;
        private Label lblProductId;
        private Label label2;
        private Label label1;
        private NumericUpDown nudQuantity;
        private ComboBox cbReferenceTypeId;
        private Label label3;
        private LinkLabel linkSelectReference;
        private Label lblReferenceId;
        private Label label8;
        private Label label9;
        private DateTimePicker dtpMovementDate;
    }
}
