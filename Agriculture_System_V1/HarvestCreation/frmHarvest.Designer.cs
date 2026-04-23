namespace Agriculture_System_V1.HarvestCreation
{
    partial class frmHarvest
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
            ucHarvest1 = new Agriculture_System_V1.UserControles.Harvests.ucHarvest();
            SuspendLayout();
            // 
            // btnNew
            // 
            btnNew.Location = new Point(252, 328);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 11;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(313, 328);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(55, 33);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ucHarvest1
            // 
            ucHarvest1.Location = new Point(13, 3);
            ucHarvest1.Name = "ucHarvest1";
            ucHarvest1.Size = new Size(355, 319);
            ucHarvest1.TabIndex = 12;
            // 
            // frmHarvest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 372);
            Controls.Add(ucHarvest1);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmHarvest";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmHarvest";
            ResumeLayout(false);
        }

        #endregion
        private Button btnNew;
        private Button btnSave;
        private UserControles.Harvests.ucHarvest ucHarvest1;
    }
}