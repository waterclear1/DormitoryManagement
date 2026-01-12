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
    public partial class FrmReport : Form
    {
        private readonly IRoomService _roomService;
        private readonly IStudentService _studentService;

        public FrmReport(IRoomService roomService, IStudentService studentService)
        {
            InitializeComponent();
            _roomService = roomService;
            _studentService = studentService;
        }

        private async void FrmReport_Load(object sender, EventArgs e)
        {
            await LoadStatistics();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadStatistics();
        }

        private async Task LoadStatistics()
        {
            // Lấy dữ liệu từ Service
            var rooms = await _roomService.GetAllRoomsAsync();
            var students = await _studentService.GetAllStudentsAsync();

            // SỬ DỤNG LINQ ĐỂ THỐNG KÊ TRÊN RAM
            int totalRooms = rooms.Count();
            int fullRooms = rooms.Count(r => r.CurrentCapacity >= r.Capacity);
            int availableBeds = rooms.Sum(r => r.Capacity - r.CurrentCapacity);
            int activeStudents = students.Count(s => s.Status == StudentStatus.Active);

            // Hiển thị lên giao diện
            lblTotalRooms.Text = totalRooms.ToString();
            lblFullRooms.Text = fullRooms.ToString();
            lblAvailableBeds.Text = availableBeds.ToString();
            lblTotalStudents.Text = activeStudents.ToString();
        }
    }
}
