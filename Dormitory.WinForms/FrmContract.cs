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
using Dormitory.Domain.Entities;
namespace Dormitory.WinForms
{
    public partial class FrmContract : Form
    {
        private readonly IContractService _contractService;
        private readonly IRoomService _roomService;
        private readonly IStudentService _studentService;

        public FrmContract(IContractService contractService, IRoomService roomService, IStudentService studentService)
        {
            InitializeComponent();
            _contractService = contractService;
            _roomService = roomService;
            _studentService = studentService;
        }

        private async void FrmContract_Load(object sender, EventArgs e)
        {
            await LoadInitialData();
        }

        private async Task LoadInitialData()
        {
            // 1. Nạp danh sách Sinh viên
            var students = await _studentService.GetAllStudentsAsync();
            cboStudent.DataSource = students.ToList();
            cboStudent.DisplayMember = "FullName";
            cboStudent.ValueMember = "StudentId";

            // 2. Nạp danh sách Phòng (Chỉ lấy phòng chưa đầy)
            var rooms = await _roomService.GetAllRoomsAsync();
            cboRoom.DataSource = rooms.Where(r => r.CurrentCapacity < r.Capacity).ToList();
            cboRoom.DisplayMember = "RoomNumber";
            cboRoom.ValueMember = "RoomId";

            // 3. Nạp danh sách Hợp đồng lên Grid
            await RefreshContractGrid();
        }

        private async Task RefreshContractGrid()
        {
            var contracts = await _contractService.GetAllContractsAsync();

            // Sử dụng LINQ Select để chọn ra các trường muốn hiển thị
            dgvContracts.DataSource = contracts.Select(c => new
            {
                ID = c.ContractId,
                StudentName = c.Student?.FullName, // Chỉ lấy Tên sinh viên
                RoomNumber = c.Room?.RoomNumber,   // Chỉ lấy Số phòng
                StartDate = c.StartDate.ToShortDateString(),
                EndDate = c.EndDate.ToShortDateString(),
                Fee = c.MonthlyFee,
                Status = c.Status
            }).ToList();

            // Tùy chỉnh tiêu đề cột (Optional)
            dgvContracts.Columns["StudentName"].HeaderText = "Tên Sinh Viên";
            dgvContracts.Columns["RoomNumber"].HeaderText = "Số Phòng";
        }
        

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            if (cboStudent.SelectedValue == null || cboRoom.SelectedValue == null) return;

            var newContract = new Contract
            {
                StudentId = (int)cboStudent.SelectedValue,
                RoomId = (int)cboRoom.SelectedValue,
                StartDate = dtpStartDate.Value,
                EndDate = dtpEndDate.Value,
                MonthlyFee = decimal.Parse(txtFee.Text),
                Status = "Active"
            };

            // Gọi Transaction xử lý: Thêm hợp đồng + Tăng CurrentCapacity của Room
            var result = await _contractService.CreateContractWithTransactionAsync(newContract);

            if (result == "Thành công")
            {
                MessageBox.Show("Lập hợp đồng thành công!");
                await LoadInitialData(); // Cập nhật lại danh sách phòng (vì CurrentCapacity đã đổi)
            }
            else
            {
                MessageBox.Show("Lỗi: " + result);
            }
        }
    }
}