namespace Dormitory.WinForms
{
    partial class FrmContract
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
            cboStudent = new ComboBox();
            cboRoom = new ComboBox();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            txtFee = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label1 = new Label();
            label5 = new Label();
            dgvContracts = new DataGridView();
            btnCreate = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvContracts).BeginInit();
            SuspendLayout();
            // 
            // cboStudent
            // 
            cboStudent.FormattingEnabled = true;
            cboStudent.Location = new Point(12, 40);
            cboStudent.Name = "cboStudent";
            cboStudent.Size = new Size(182, 28);
            cboStudent.TabIndex = 0;
            // 
            // cboRoom
            // 
            cboRoom.FormattingEnabled = true;
            cboRoom.Location = new Point(219, 40);
            cboRoom.Name = "cboRoom";
            cboRoom.Size = new Size(118, 28);
            cboRoom.TabIndex = 0;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(12, 95);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(250, 27);
            dtpStartDate.TabIndex = 1;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(291, 95);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(250, 27);
            dtpEndDate.TabIndex = 2;
            // 
            // txtFee
            // 
            txtFee.Location = new Point(12, 149);
            txtFee.Name = "txtFee";
            txtFee.Size = new Size(125, 27);
            txtFee.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 5;
            label2.Text = "chọn sinh viên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(219, 9);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 5;
            label3.Text = "chọn phòng";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 72);
            label4.Name = "label4";
            label4.Size = new Size(99, 20);
            label4.TabIndex = 5;
            label4.Text = "Ngày bắt đầu";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(287, 72);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 5;
            label1.Text = "Ngày kết thúc";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 126);
            label5.Name = "label5";
            label5.Size = new Size(163, 20);
            label5.TabIndex = 5;
            label5.Text = "Tiền phòng hàng tháng";
            // 
            // dgvContracts
            // 
            dgvContracts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContracts.Location = new Point(12, 250);
            dgvContracts.Name = "dgvContracts";
            dgvContracts.RowHeadersWidth = 51;
            dgvContracts.Size = new Size(776, 188);
            dgvContracts.TabIndex = 6;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(580, 172);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(170, 57);
            btnCreate.TabIndex = 7;
            btnCreate.Text = "Lập hợp đồng";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // FrmContract
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCreate);
            Controls.Add(dgvContracts);
            Controls.Add(label5);
            Controls.Add(label1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtFee);
            Controls.Add(dtpEndDate);
            Controls.Add(dtpStartDate);
            Controls.Add(cboRoom);
            Controls.Add(cboStudent);
            Name = "FrmContract";
            Text = "FrmContract";
            Load += FrmContract_Load;
            ((System.ComponentModel.ISupportInitialize)dgvContracts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboStudent;
        private ComboBox cboRoom;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private TextBox txtFee;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label1;
        private Label label5;
        private DataGridView dgvContracts;
        private Button btnCreate;
    }
}