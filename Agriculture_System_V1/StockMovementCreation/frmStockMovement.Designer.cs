namespace Agriculture_System_V1.StockMovementCreation
{
    partial class frmStockMovement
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
            ucStockMovement1 = new Agriculture_System_V1.UserControles.StockMovements.ucStockMovement();
            SuspendLayout();
            // 
            // btnNew
            // 
            btnNew.Location = new Point(280, 421);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 14;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(341, 421);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(55, 33);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ucStockMovement1
            // 
            ucStockMovement1.Location = new Point(10, 7);
            ucStockMovement1.Name = "ucStockMovement1";
            ucStockMovement1.Size = new Size(388, 408);
            ucStockMovement1.TabIndex = 15;
            // 
            // frmStockMovement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 469);
            Controls.Add(ucStockMovement1);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmStockMovement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmStockMovement";
            ResumeLayout(false);
        }

        #endregion

        private Button btnNew;
        private Button btnSave;
        private UserControles.StockMovements.ucStockMovement ucStockMovement1;
    }
}