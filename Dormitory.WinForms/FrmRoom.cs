using Dormitory.Domain.Entities;
using Dormitory.Services.Interfaces;

namespace Dormitory.WinForms
{
    public partial class FrmRoom : Form
    {
        private readonly IRoomService _roomService;
        // Đây là nơi lưu trữ dữ liệu trên RAM ở Client
        private List<Room> _allRoomsInRAM = new List<Room>();

        public FrmRoom(IRoomService roomService)
        {
            InitializeComponent();
            _roomService = roomService;
        }

        private async void FrmRoom_Load(object sender, EventArgs e)
        {
            await LoadDataToRAM();
        }

        private async Task LoadDataToRAM()
        {
            // Lấy dữ liệu 1 lần duy nhất từ DB
            var data = await _roomService.GetAllRoomsAsync();
            _allRoomsInRAM = data.ToList();
            dgvRooms.DataSource = _allRoomsInRAM;
        }

        // CHỨC NĂNG SEARCH TRÊN RAM DÙNG LINQ
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.ToLower();
            // Truy vấn trực tiếp trên danh sách trong RAM, không gọi DB
            var filteredData = _allRoomsInRAM
                .Where(r => r.RoomNumber.ToLower().Contains(keyword))
                .ToList();
            dgvRooms.DataSource = filteredData;
        }
    }
}
