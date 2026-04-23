namespace Agriculture_System_V1.ProductCreation
{
    partial class frmProduct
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
            ucProduct1 = new Agriculture_System_V1.UserControles.Products.ucProduct();
            btnSave = new Button();
            btnNew = new Button();
            SuspendLayout();
            // 
            // ucProduct1
            // 
            ucProduct1.Location = new Point(0, -2);
            ucProduct1.Name = "ucProduct1";
            ucProduct1.Size = new Size(365, 276);
            ucProduct1.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(305, 265);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(60, 37);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(244, 267);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 3;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // frmProduct
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(364, 299);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            Controls.Add(ucProduct1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmProduct";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmProduct";
            ResumeLayout(false);
        }

        #endregion

        private UserControles.Products.ucProduct ucProduct1;
        private Button btnSave;
        private Button btnNew;
    }
}