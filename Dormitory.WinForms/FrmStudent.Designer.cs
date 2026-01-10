namespace Dormitory.WinForms
{
    partial class FrmStudent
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
            dgvStudents = new DataGridView();
            txtSearch = new TextBox();
            txtFullName = new TextBox();
            txtStudentCode = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            dtpBirthDate = new DateTimePicker();
            cboGender = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnAdd = new Button();
            btn_Delete = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(12, 250);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.Size = new Size(776, 188);
            dgvStudents.TabIndex = 0;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 24);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(125, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(12, 77);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(125, 27);
            txtFullName.TabIndex = 1;
            // 
            // txtStudentCode
            // 
            txtStudentCode.Location = new Point(12, 182);
            txtStudentCode.Name = "txtStudentCode";
            txtStudentCode.Size = new Size(125, 27);
            txtStudentCode.TabIndex = 1;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(381, 129);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(125, 27);
            txtPhoneNumber.TabIndex = 1;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(12, 129);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(348, 27);
            txtAddress.TabIndex = 1;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Location = new Point(256, 77);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(250, 27);
            dtpBirthDate.TabIndex = 2;
            // 
            // cboGender
            // 
            cboGender.FormattingEnabled = true;
            cboGender.Location = new Point(143, 76);
            cboGender.Name = "cboGender";
            cboGender.Size = new Size(107, 28);
            cboGender.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 1);
            label1.Name = "label1";
            label1.Size = new Size(70, 20);
            label1.TabIndex = 4;
            label1.Text = "Tìm kiếm";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 54);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 4;
            label2.Text = "Họ và tên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(143, 53);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 4;
            label3.Text = "Giới tính";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(256, 53);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 4;
            label4.Text = "Ngày sinh";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 107);
            label5.Name = "label5";
            label5.Size = new Size(55, 20);
            label5.TabIndex = 4;
            label5.Text = "Địa chỉ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 159);
            label6.Name = "label6";
            label6.Size = new Size(39, 20);
            label6.TabIndex = 4;
            label6.Text = "MSV";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(381, 106);
            label7.Name = "label7";
            label7.Size = new Size(35, 20);
            label7.TabIndex = 4;
            label7.Text = "SDT";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(324, 182);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(92, 27);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(525, 182);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(92, 27);
            btn_Delete.TabIndex = 5;
            btn_Delete.Text = "Xóa ";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(427, 182);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(92, 27);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(623, 182);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(92, 27);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // FrmStudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnUpdate);
            Controls.Add(btnClear);
            Controls.Add(btn_Delete);
            Controls.Add(btnAdd);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cboGender);
            Controls.Add(dtpBirthDate);
            Controls.Add(txtAddress);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtStudentCode);
            Controls.Add(txtFullName);
            Controls.Add(txtSearch);
            Controls.Add(dgvStudents);
            Name = "FrmStudent";
            Text = "FrmStudent";
            Load += FrmStudent_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudents;
        private TextBox txtSearch;
        private TextBox txtFullName;
        private TextBox txtStudentCode;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private DateTimePicker dtpBirthDate;
        private ComboBox cboGender;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button btn_Delete;
        private Button btnAdd;
        private Button btnClear;
        private Button btnUpdate;

    }
}