using Dormitory.Domain.Entities;
using Dormitory.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dormitory.WinForms
{
    public partial class FrmStudent : Form
    {
        private readonly IStudentService _studentService;
        // Danh sách lưu trữ trên RAM để thực hiện Search/CRUD nhanh (Tiêu chí giảng viên)
        private List<Student> _allStudentsInRAM = new List<Student>();

        public FrmStudent(IStudentService studentService)
        {
            InitializeComponent();
            _studentService = studentService;
        }

        private async void FrmStudent_Load(object sender, EventArgs e)
        {
            // 1. Nạp danh sách Gender vào ComboBox từ Enum
            cboGender.DataSource = Enum.GetValues(typeof(Gender));

            // 2. Nạp dữ liệu từ DB vào RAM lần đầu tiên
            await LoadDataToRAM();
        }

        private async Task LoadDataToRAM()
        {
            // Lấy dữ liệu 1 lần duy nhất từ database
            var data = await _studentService.GetAllStudentsAsync();
            _allStudentsInRAM = data.ToList();
            dgvStudents.DataSource = _allStudentsInRAM;
        }

        // --- CHỨC NĂNG TÌM KIẾM TRÊN RAM (SỬ DỤNG LINQ) ---
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.ToLower();
            // Truy vấn trực tiếp trên danh sách RAM
            var filteredData = _allStudentsInRAM
                .Where(s => s.FullName.ToLower().Contains(keyword) ||
                            s.StudentCode.ToLower().Contains(keyword))
                .ToList();
            dgvStudents.DataSource = filteredData;
        }

        // --- ĐỔ DỮ LIỆU LÊN CONTROL KHI CLICK VÀO GRID ---
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var student = dgvStudents.Rows[e.RowIndex].DataBoundItem as Student;
                if (student != null)
                {
                    txtStudentCode.Text = student.StudentCode;
                    txtFullName.Text = student.FullName;
                    dtpBirthDate.Value = student.BirthDate;
                    txtAddress.Text = student.Address;
                    txtPhoneNumber.Text = student.PhoneNumber;

                    // Hiển thị Enum tương ứng trên ComboBox
                    cboGender.SelectedItem = student.Gender;

                    // Lưu ID vào Tag để dùng cho Update/Delete
                    this.Tag = student.StudentId;
                }
            }
        }

        // --- CHỨC NĂNG THÊM (ADD) ---
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var newStudent = new Student
                {
                    StudentCode = txtStudentCode.Text,
                    FullName = txtFullName.Text,
                    BirthDate = dtpBirthDate.Value,
                    Address = txtAddress.Text,
                    PhoneNumber = txtPhoneNumber.Text,
                    Gender = (Gender)cboGender.SelectedItem,
                    Status = StudentStatus.Active // Mặc định khi thêm mới
                };

                await _studentService.AddStudentAsync(newStudent);

                // Cập nhật RAM ngay lập tức (Không gọi lại DB)
                _allStudentsInRAM.Add(newStudent);
                RefreshGrid();

                btnClear_Click(null, null);
                MessageBox.Show("Thêm sinh viên thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // --- CHỨC NĂNG CẬP NHẬT (UPDATE) ---
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (this.Tag == null) return;
            int studentId = (int)this.Tag;

            // Tìm và sửa trực tiếp trên đối tượng trong RAM
            var studentInRAM = _allStudentsInRAM.FirstOrDefault(s => s.StudentId == studentId);
            if (studentInRAM != null)
            {
                studentInRAM.StudentCode = txtStudentCode.Text;
                studentInRAM.FullName = txtFullName.Text;
                studentInRAM.BirthDate = dtpBirthDate.Value;
                studentInRAM.Address = txtAddress.Text;
                studentInRAM.PhoneNumber = txtPhoneNumber.Text;
                studentInRAM.Gender = (Gender)cboGender.SelectedItem;

                await _studentService.UpdateStudentAsync(studentInRAM);

                dgvStudents.Refresh(); // Grid tự cập nhật vì đang bind tới đối tượng này
                MessageBox.Show("Cập nhật thành công!");
            }
        }

        // --- CHỨC NĂNG XÓA (DELETE) ---
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.Tag == null) return;
            int studentId = (int)this.Tag;

            if (MessageBox.Show("Xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await _studentService.DeleteStudentAsync(studentId);

                // Xóa khỏi RAM
                var toRemove = _allStudentsInRAM.FirstOrDefault(s => s.StudentId == studentId);
                if (toRemove != null) _allStudentsInRAM.Remove(toRemove);

                RefreshGrid();
                btnClear_Click(null, null);
                MessageBox.Show("Đã xóa dữ liệu!");
            }
        }

        // --- LÀM TRỐNG Ô NHẬP LIỆU ---
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtStudentCode.Clear();
            txtFullName.Clear();
            txtAddress.Clear();
            txtPhoneNumber.Clear();
            dtpBirthDate.Value = DateTime.Now;
            this.Tag = null;
        }

        private void RefreshGrid()
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = _allStudentsInRAM;
        }
    }
}