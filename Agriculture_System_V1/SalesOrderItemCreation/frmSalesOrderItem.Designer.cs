namespace Agriculture_System_V1.SalesOrderItemCreation
{
    partial class frmSalesOrderItem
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
            btnNew = new Button();
            btnSave = new Button();
            ucSalesOrderItem1 = new Agriculture_System_V1.UserControles.SalesOrderItem.ucSalesOrderItem();
            SuspendLayout();
            // 
            // btnNew
            // 
            btnNew.Location = new Point(307, 345);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 13;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(368, 345);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(55, 33);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ucSalesOrderItem1
            // 
            ucSalesOrderItem1.Location = new Point(11, 8);
            ucSalesOrderItem1.Name = "ucSalesOrderItem1";
            ucSalesOrderItem1.Size = new Size(415, 331);
            ucSalesOrderItem1.TabIndex = 14;
            // 
            // frmSalesOrderItem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(441, 398);
            Controls.Add(ucSalesOrderItem1);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmSalesOrderItem";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmSalesOrderItem";
            ResumeLayout(false);
        }

        #endregion

        private Button btnNew;
        private Button btnSave;
        private UserControles.SalesOrderItem.ucSalesOrderItem ucSalesOrderItem1;
    }
}