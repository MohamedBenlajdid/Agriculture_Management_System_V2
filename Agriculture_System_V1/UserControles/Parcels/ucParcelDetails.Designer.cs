namespace Agriculture_System_V1.UserControles.Parcels
{
    partial class ucParcelDetails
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
            lblFarmName = new Label();
            label5 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            lblParcelId = new Label();
            label2 = new Label();
            label1 = new Label();
            lblName = new Label();
            lblArea = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblFarmName
            // 
            lblFarmName.AutoSize = true;
            lblFarmName.Location = new Point(99, 171);
            lblFarmName.Name = "lblFarmName";
            lblFarmName.Size = new Size(30, 15);
            lblFarmName.TabIndex = 35;
            lblFarmName.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 171);
            label5.Name = "label5";
            label5.Size = new Size(78, 15);
            label5.TabIndex = 34;
            label5.Text = "Farm Name : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 230);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 32;
            label3.Text = "Area : ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__9_;
            pictureBox1.Location = new Point(82, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 30;
            pictureBox1.TabStop = false;
            // 
            // lblParcelId
            // 
            lblParcelId.AutoSize = true;
            lblParcelId.Location = new Point(99, 147);
            lblParcelId.Name = "lblParcelId";
            lblParcelId.Size = new Size(30, 15);
            lblParcelId.TabIndex = 29;
            lblParcelId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 147);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 28;
            label2.Text = "Parcel Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 201);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 27;
            label1.Text = "Name : ";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(99, 201);
            lblName.Name = "lblName";
            lblName.Size = new Size(30, 15);
            lblName.TabIndex = 36;
            lblName.Text = "[???]";
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Location = new Point(99, 230);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(30, 15);
            lblArea.TabIndex = 37;
            lblArea.Text = "[???]";
            // 
            // ucParcelDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblArea);
            Controls.Add(lblName);
            Controls.Add(lblFarmName);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(lblParcelId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucParcelDetails";
            Size = new Size(355, 283);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFarmName;
        private Label label5;
        private Label label3;
        private PictureBox pictureBox1;
        private Label lblParcelId;
        private Label label2;
        private Label label1;
        private Label lblName;
        private Label lblArea;
    }
}
