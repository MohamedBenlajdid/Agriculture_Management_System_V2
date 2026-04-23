namespace Agriculture_System_V1.WorkerCreation
{
    partial class frmWorker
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
            ucWorker1 = new Agriculture_System_V1.UserControles.Workers.ucWorker();
            SuspendLayout();
            // 
            // btnNew
            // 
            btnNew.Location = new Point(278, 277);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 33);
            btnNew.TabIndex = 4;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(339, 277);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(55, 33);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ucWorker1
            // 
            ucWorker1.Location = new Point(15, 7);
            ucWorker1.Name = "ucWorker1";
            ucWorker1.Size = new Size(367, 263);
            ucWorker1.TabIndex = 5;
            // 
            // frmWorker
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(406, 322);
            Controls.Add(ucWorker1);
            Controls.Add(btnNew);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmWorker";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmWorker";
            ResumeLayout(false);
        }

        #endregion

        private Button btnNew;
        private Button btnSave;
        private UserControles.Workers.ucWorker ucWorker1;
    }
}