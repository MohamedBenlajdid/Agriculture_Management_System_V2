namespace Agriculture_System_V1.PlantingCreation
{
    partial class frmPlanting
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
            ucPlanting1 = new Agriculture_System_V1.UserControles.Planting.ucPlanting();
            SuspendLayout();
            // 
            // btnNew
            // 
            btnNew.Location = new Point(267, 356);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 11;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(328, 355);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(55, 33);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ucPlanting1
            // 
            ucPlanting1.Location = new Point(1, 2);
            ucPlanting1.Name = "ucPlanting1";
            ucPlanting1.Size = new Size(382, 348);
            ucPlanting1.TabIndex = 12;
            // 
            // frmPlanting
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(392, 401);
            Controls.Add(ucPlanting1);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmPlanting";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmPlanting";
            ResumeLayout(false);
        }

        #endregion
        private Button btnNew;
        private Button btnSave;
        private UserControles.Planting.ucPlanting ucPlanting1;
    }
}