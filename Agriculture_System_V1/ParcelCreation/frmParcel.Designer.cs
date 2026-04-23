namespace Agriculture_System_V1.ParcelCreation
{
    partial class frmParcel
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
            ucParcel1 = new Agriculture_System_V1.UserControles.Parcels.ucParcel();
            SuspendLayout();
            // 
            // btnNew
            // 
            btnNew.Location = new Point(246, 292);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 8;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(307, 292);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(55, 33);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ucParcel1
            // 
            ucParcel1.Location = new Point(2, 3);
            ucParcel1.Name = "ucParcel1";
            ucParcel1.Size = new Size(361, 287);
            ucParcel1.TabIndex = 9;
            // 
            // frmParcel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(367, 332);
            Controls.Add(ucParcel1);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmParcel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmParcel";
            ResumeLayout(false);
        }

        #endregion
        private Button btnNew;
        private Button btnSave;
        private UserControles.Parcels.ucParcel ucParcel1;
    }
}