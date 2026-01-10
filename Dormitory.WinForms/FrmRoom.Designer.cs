namespace Dormitory.WinForms
{
    partial class FrmRoom
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvRooms = new DataGridView();
            txtSearch = new TextBox();
            label1 = new Label();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtRoomNumber = new TextBox();
            numCapacity = new NumericUpDown();
            txtPrice = new TextBox();
            txtStatus = new ComboBox();
            txtDescription = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
            SuspendLayout();
            // 
            // dgvRooms
            // 
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRooms.Location = new Point(12, 250);
            dgvRooms.Name = "dgvRooms";
            dgvRooms.RowHeadersWidth = 51;
            dgvRooms.Size = new Size(776, 188);
            dgvRooms.TabIndex = 0;
            dgvRooms.CellClick += dgvRooms_CellClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 32);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(125, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 2;
            label1.Text = "tim kiem";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(380, 143);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Them";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(480, 143);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Cap nhat";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(580, 143);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Xoa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtRoomNumber
            // 
            txtRoomNumber.Location = new Point(12, 82);
            txtRoomNumber.Name = "txtRoomNumber";
            txtRoomNumber.Size = new Size(125, 27);
            txtRoomNumber.TabIndex = 6;
            // 
            // numCapacity
            // 
            numCapacity.Location = new Point(164, 82);
            numCapacity.Name = "numCapacity";
            numCapacity.Size = new Size(84, 27);
            numCapacity.TabIndex = 7;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(282, 82);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(125, 27);
            txtPrice.TabIndex = 8;
            // 
            // txtStatus
            // 
            txtStatus.FormattingEnabled = true;
            txtStatus.Location = new Point(437, 82);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(151, 28);
            txtStatus.TabIndex = 9;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(619, 83);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(146, 27);
            txtDescription.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 59);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 11;
            label2.Text = "Nhập số phòng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(164, 59);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 11;
            label3.Text = "Nhập sức chứa";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(282, 59);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 11;
            label4.Text = "Nhập đơn giá";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(437, 59);
            label5.Name = "label5";
            label5.Size = new Size(113, 20);
            label5.TabIndex = 11;
            label5.Text = "Nhập trạng thái";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(619, 60);
            label6.Name = "label6";
            label6.Size = new Size(88, 20);
            label6.TabIndex = 11;
            label6.Text = "Nhập mô tả";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(680, 143);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // FrmRoom
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtDescription);
            Controls.Add(txtStatus);
            Controls.Add(txtPrice);
            Controls.Add(numCapacity);
            Controls.Add(txtRoomNumber);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(label1);
            Controls.Add(txtSearch);
            Controls.Add(dgvRooms);
            Name = "FrmRoom";
            Text = "Form Room ";
            Load += FrmRoom_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvRooms;
        private TextBox txtSearch;
        private Label label1;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtRoomNumber;
        private NumericUpDown numCapacity;
        private TextBox txtPrice;
        private ComboBox txtStatus;
        private TextBox txtDescription;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnClear;
    }
}
