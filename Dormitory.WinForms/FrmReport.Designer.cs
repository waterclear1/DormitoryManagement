namespace Dormitory.WinForms
{
    partial class FrmReport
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblTotalRooms = new Label();
            lblFullRooms = new Label();
            lblAvailableBeds = new Label();
            lblTotalStudents = new Label();
            btnRefresh = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(56, 35);
            label1.Name = "label1";
            label1.Size = new Size(109, 20);
            label1.TabIndex = 0;
            label1.Text = "Tổng số phòng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(242, 35);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 0;
            label2.Text = "Phòng đã đầy";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(437, 35);
            label3.Name = "label3";
            label3.Size = new Size(122, 20);
            label3.TabIndex = 0;
            label3.Text = "Số chỗ còn trống";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(619, 35);
            label4.Name = "label4";
            label4.Size = new Size(104, 20);
            label4.TabIndex = 0;
            label4.Text = "Tổng sinh viên";
            // 
            // lblTotalRooms
            // 
            lblTotalRooms.AutoSize = true;
            lblTotalRooms.Location = new Point(82, 81);
            lblTotalRooms.Name = "lblTotalRooms";
            lblTotalRooms.Size = new Size(50, 20);
            lblTotalRooms.TabIndex = 1;
            lblTotalRooms.Text = "label5";
            // 
            // lblFullRooms
            // 
            lblFullRooms.AutoSize = true;
            lblFullRooms.Location = new Point(269, 81);
            lblFullRooms.Name = "lblFullRooms";
            lblFullRooms.Size = new Size(50, 20);
            lblFullRooms.TabIndex = 1;
            lblFullRooms.Text = "label5";
            // 
            // lblAvailableBeds
            // 
            lblAvailableBeds.AutoSize = true;
            lblAvailableBeds.Location = new Point(473, 81);
            lblAvailableBeds.Name = "lblAvailableBeds";
            lblAvailableBeds.Size = new Size(50, 20);
            lblAvailableBeds.TabIndex = 1;
            lblAvailableBeds.Text = "label5";
            // 
            // lblTotalStudents
            // 
            lblTotalStudents.AutoSize = true;
            lblTotalStudents.Location = new Point(643, 81);
            lblTotalStudents.Name = "lblTotalStudents";
            lblTotalStudents.Size = new Size(50, 20);
            lblTotalStudents.TabIndex = 1;
            lblTotalStudents.Text = "label5";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(619, 175);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(117, 41);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // FrmReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRefresh);
            Controls.Add(lblTotalStudents);
            Controls.Add(lblAvailableBeds);
            Controls.Add(lblFullRooms);
            Controls.Add(lblTotalRooms);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmReport";
            Text = "FrmReport";
            Load += FrmReport_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblTotalRooms;
        private Label lblFullRooms;
        private Label lblAvailableBeds;
        private Label lblTotalStudents;
        private Button btnRefresh;
    }
}