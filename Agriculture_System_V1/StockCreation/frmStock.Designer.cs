namespace Agriculture_System_V1.StockCreation
{
    partial class frmStock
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
            ucStock1 = new Agriculture_System_V1.UserControles.Stocks.ucStock();
            SuspendLayout();
            // 
            // btnNew
            // 
            btnNew.Location = new Point(262, 288);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 11;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(323, 288);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(55, 33);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ucStock1
            // 
            ucStock1.Location = new Point(13, 8);
            ucStock1.Name = "ucStock1";
            ucStock1.Size = new Size(370, 274);
            ucStock1.TabIndex = 12;
            // 
            // frmStock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(401, 335);
            Controls.Add(ucStock1);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmStock";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmStock";
            ResumeLayout(false);
        }

        #endregion
        private Button btnNew;
        private Button btnSave;
        private UserControles.Stocks.ucStock ucStock1;
    }
}