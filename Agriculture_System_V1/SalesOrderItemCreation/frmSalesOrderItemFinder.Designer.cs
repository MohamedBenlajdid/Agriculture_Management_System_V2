namespace Agriculture_System_V1.SalesOrderItemCreation
{
    partial class frmSalesOrderItemFinder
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnSelect = new Button();
            groupBox1 = new GroupBox();
            btnSave = new Button();
            txtFilterValue = new TextBox();
            label2 = new Label();
            cbFilterBy = new ComboBox();
            label1 = new Label();
            ucSalesOrderItemDetails1 = new Agriculture_System_V1.UserControles.SalesOrderItem.ucSalesOrderItemDetails();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(451, 378);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(55, 23);
            btnSelect.TabIndex = 22;
            btnSelect.Text = "Select";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(txtFilterValue);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cbFilterBy);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(11, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(453, 52);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filter Box :";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(406, 18);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(45, 23);
            btnSave.TabIndex = 4;
            btnSave.Text = "Find";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSearch_Click;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(244, 18);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(143, 23);
            txtFilterValue.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(194, 21);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 2;
            label2.Text = "Value : ";
            // 
            // cbFilterBy
            // 
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Location = new Point(73, 18);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(106, 23);
            cbFilterBy.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 21);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 0;
            label1.Text = "Filter By : ";
            // 
            // ucSalesOrderItemDetails1
            // 
            ucSalesOrderItemDetails1.Location = new Point(58, 63);
            ucSalesOrderItemDetails1.Name = "ucSalesOrderItemDetails1";
            ucSalesOrderItemDetails1.Size = new Size(373, 338);
            ucSalesOrderItemDetails1.TabIndex = 23;
            // 
            // frmSalesOrderItemFinder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(518, 420);
            Controls.Add(ucSalesOrderItemDetails1);
            Controls.Add(btnSelect);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmSalesOrderItemFinder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmSalesOrderItemFinder";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnSelect;
        private GroupBox groupBox1;
        private Button btnSave;
        private TextBox txtFilterValue;
        private Label label2;
        private ComboBox cbFilterBy;
        private Label label1;
        private UserControles.SalesOrderItem.ucSalesOrderItemDetails ucSalesOrderItemDetails1;
    }
}