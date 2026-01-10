namespace Dormitory.WinForms
{
    partial class FrmMain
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
            btnStudent = new Button();
            btnRoom = new Button();
            btnContract = new Button();
            btnReport = new Button();
            SuspendLayout();
            // 
            // btnStudent
            // 
            btnStudent.Location = new Point(429, 82);
            btnStudent.Name = "btnStudent";
            btnStudent.Size = new Size(225, 103);
            btnStudent.TabIndex = 0;
            btnStudent.Text = "Student";
            btnStudent.UseVisualStyleBackColor = true;
            btnStudent.Click += btnStudent_Click;
            // 
            // btnRoom
            // 
            btnRoom.Location = new Point(124, 82);
            btnRoom.Name = "btnRoom";
            btnRoom.Size = new Size(215, 103);
            btnRoom.TabIndex = 0;
            btnRoom.Text = "Room";
            btnRoom.UseVisualStyleBackColor = true;
            btnRoom.Click += btnRoom_Click;
            // 
            // btnContract
            // 
            btnContract.Location = new Point(124, 262);
            btnContract.Name = "btnContract";
            btnContract.Size = new Size(215, 103);
            btnContract.TabIndex = 0;
            btnContract.Text = "Contract";
            btnContract.UseVisualStyleBackColor = true;
            btnContract.Click += btnContract_Click;
            // 
            // btnReport
            // 
            btnReport.Location = new Point(429, 262);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(215, 103);
            btnReport.TabIndex = 0;
            btnReport.Text = "Report";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRoom);
            Controls.Add(btnReport);
            Controls.Add(btnContract);
            Controls.Add(btnStudent);
            Name = "FrmMain";
            Text = "FrmMain";
            ResumeLayout(false);
        }

        #endregion

        private Button btnStudent;
        private Button btnRoom;
        private Button btnContract;
        private Button btnReport;
    }
}