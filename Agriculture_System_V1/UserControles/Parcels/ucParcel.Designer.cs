namespace Agriculture_System_V1.UserControles.Parcels
{
    partial class ucParcel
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
            lblParcelId = new Label();
            label2 = new Label();
            label1 = new Label();
            txtArea = new TextBox();
            label3 = new Label();
            lblFarmId = new Label();
            label5 = new Label();
            linkSelectFarm = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(88, 198);
            txtName.Name = "txtName";
            txtName.Size = new Size(215, 23);
            txtName.TabIndex = 21;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pngwing_com__9_;
            pictureBox1.Location = new Point(86, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // lblParcelId
            // 
            lblParcelId.AutoSize = true;
            lblParcelId.Location = new Point(103, 147);
            lblParcelId.Name = "lblParcelId";
            lblParcelId.Size = new Size(30, 15);
            lblParcelId.TabIndex = 19;
            lblParcelId.Text = "[???]";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 147);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 18;
            label2.Text = "Parcel Id : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 201);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 17;
            label1.Text = "Name : ";
            // 
            // txtArea
            // 
            txtArea.Location = new Point(88, 227);
            txtArea.Name = "txtArea";
            txtArea.Size = new Size(215, 23);
            txtArea.TabIndex = 23;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 230);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 22;
            label3.Text = "Area : ";
            // 
            // lblFarmId
            // 
            lblFarmId.AutoSize = true;
            lblFarmId.Location = new Point(103, 171);
            lblFarmId.Name = "lblFarmId";
            lblFarmId.Size = new Size(30, 15);
            lblFarmId.TabIndex = 25;
            lblFarmId.Text = "[???]";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 171);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 24;
            label5.Text = "Farm Id : ";
            // 
            // linkSelectFarm
            // 
            linkSelectFarm.AutoSize = true;
            linkSelectFarm.Location = new Point(193, 171);
            linkSelectFarm.Name = "linkSelectFarm";
            linkSelectFarm.Size = new Size(144, 15);
            linkSelectFarm.TabIndex = 26;
            linkSelectFarm.TabStop = true;
            linkSelectFarm.Text = "Click Here To Select Farm ";
            linkSelectFarm.LinkClicked += linkSelectFarm_LinkClicked;
            // 
            // ucParcel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(linkSelectFarm);
            Controls.Add(lblFarmId);
            Controls.Add(label5);
            Controls.Add(txtArea);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(pictureBox1);
            Controls.Add(lblParcelId);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ucParcel";
            Size = new Size(361, 287);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private PictureBox pictureBox1;
        private Label lblParcelId;
        private Label label2;
        private Label label1;
        private TextBox txtArea;
        private Label label3;
        private Label lblFarmId;
        private Label label5;
        private LinkLabel linkSelectFarm;
    }
}
