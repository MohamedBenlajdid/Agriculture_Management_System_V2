namespace Agriculture_System_V1.SalesOrderCreation
{
    partial class frmSalesOrder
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
            ucSalesOrder1 = new Agriculture_System_V1.UserControles.SalesOrder.ucSalesOrder();
            SuspendLayout();
            // 
            // btnNew
            // 
            btnNew.Location = new Point(259, 337);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 13;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(320, 337);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(55, 33);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ucSalesOrder1
            // 
            ucSalesOrder1.Location = new Point(8, 6);
            ucSalesOrder1.Name = "ucSalesOrder1";
            ucSalesOrder1.Size = new Size(366, 325);
            ucSalesOrder1.TabIndex = 14;
            // 
            // frmSalesOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(391, 382);
            Controls.Add(ucSalesOrder1);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmSalesOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmSalesOrder";
            ResumeLayout(false);
        }

        #endregion

        private Button btnNew;
        private Button btnSave;
        private UserControles.SalesOrder.ucSalesOrder ucSalesOrder1;
    }
}