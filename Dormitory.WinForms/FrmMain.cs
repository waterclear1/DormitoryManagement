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
    public partial class FrmMain : Form
    {
        private readonly IRoomService _roomService;
        private readonly IStudentService _studentService;
        private readonly IContractService _contractService;

        public FrmMain(IRoomService roomService, IStudentService studentService, IContractService contractService)
        {
            _roomService = roomService;
            _studentService = studentService;
            _contractService = contractService;
            InitializeComponent();
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            var frm = new FrmRoom(_roomService);
            frm.ShowDialog(); // Mở cửa sổ quản lý phòng
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            var frm = new FrmStudent(_studentService);
            frm.ShowDialog(); // Mở cửa sổ quản lý sinh viên
        }

        private void btnContract_Click(object sender, EventArgs e)
        {
            // Mở Form lập hợp đồng và truyền các service cần thiết
            var frm = new FrmContract(_contractService, _roomService, _studentService);
            frm.ShowDialog();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            // Khởi tạo FrmReport và truyền các service cần thiết
            var frm = new FrmReport(_roomService, _studentService);
            frm.ShowDialog();
        }
    }
}
