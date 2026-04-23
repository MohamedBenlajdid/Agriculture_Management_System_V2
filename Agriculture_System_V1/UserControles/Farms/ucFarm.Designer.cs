namespace Agriculture_System_V1.UserControles.Farms
{
    partial class ucFarm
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtName = new TextBox();
            pictureBox1 = new PictureBox();
            lblFarmId = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(88, 173);
            txtName.Name = "txtName";
            txtName.Size = new Size(215, 23);
            txtName.TabIndex = 16;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__7_;
            pictureBox1.Location = new Point(88, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // lblFarmId
            // 
            lblFarmId.AutoSize = true;
            lblFarmId.Location = new Point(105, 147);
            lblFarmId.Name = "lblFarmId";
            lblFarmId.Size = new Size(30, 15);
            lblFarmId.TabIndex = 14;
            lblFarmId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 147);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 13;
            label2.Text = "Farm Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 176);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 12;
            label1.Text = "Name : ";
            // 
            // ucFarm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtName);
            Controls.Add(pictureBox1);
            Controls.Add(lblFarmId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucFarm";
            Size = new Size(368, 226);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private PictureBox pictureBox1;
        private Label lblFarmId;
        private Label label2;
        private Label label1;
    }
}
