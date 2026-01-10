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
            // Populate the status combobox with enum values so the dropdown shows items
            PopulateStatusCombo();
            await LoadDataToRAM();
        }

        private void PopulateStatusCombo()
        {
            // Bind enum values to the ComboBox so users can pick a RoomStatus
            txtStatus.DataSource = Enum.GetValues(typeof(RoomStatus));
            txtStatus.SelectedIndex = -1; // no selection by default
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

        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var room = dgvRooms.Rows[e.RowIndex].DataBoundItem as Room;
                if (room != null)
                {
                    txtRoomNumber.Text = room.RoomNumber;
                    numCapacity.Value = room.Capacity;
                    txtPrice.Text = room.MonthlyPrice.ToString();

                    // Hiện Status bằng chữ (tên của Enum)
                    txtStatus.Text = room.Status.ToString();

                    txtDescription.Text = room.Description;
                    this.Tag = room.RoomId;
                }
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var newRoom = new Room
                {
                    RoomNumber = txtRoomNumber.Text,
                    Capacity = (int)numCapacity.Value,
                    MonthlyPrice = decimal.Parse(txtPrice.Text),

                    // Chuyển đổi từ chữ trong TextBox ngược lại thành Enum RoomStatus
                    Status = (RoomStatus)Enum.Parse(typeof(RoomStatus), txtStatus.Text),

                    Description = txtDescription.Text
                };

                await _roomService.AddRoomAsync(newRoom);
                _allRoomsInRAM.Add(newRoom);

                dgvRooms.DataSource = null;
                dgvRooms.DataSource = _allRoomsInRAM;
                btnClear_Click(null, null); // Xóa trắng sau khi thêm
                MessageBox.Show("Thêm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message + ". Lưu ý nhập đúng tên trạng thái (ví dụ: Available).");
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (this.Tag == null) return;
            int roomId = (int)this.Tag;
            var roomInRAM = _allRoomsInRAM.FirstOrDefault(r => r.RoomId == roomId);

            if (roomInRAM != null)
            {
                try
                {
                    roomInRAM.RoomNumber = txtRoomNumber.Text;
                    roomInRAM.Capacity = (int)numCapacity.Value;
                    roomInRAM.MonthlyPrice = decimal.Parse(txtPrice.Text);

                    // Chuyển đổi từ chữ sang Enum
                    roomInRAM.Status = (RoomStatus)Enum.Parse(typeof(RoomStatus), txtStatus.Text);

                    roomInRAM.Description = txtDescription.Text;

                    await _roomService.UpdateRoomAsync(roomInRAM);
                    dgvRooms.Refresh();
                    MessageBox.Show("Cập nhật thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi định dạng: " + ex.Message);
                }
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtRoomNumber.Clear();
            numCapacity.Value = 0;
            txtPrice.Clear();
            // Clear selection of ComboBox
            txtStatus.SelectedIndex = -1;
            txtDescription.Clear();
            this.Tag = null; // Xóa ID cũ để tránh nhầm lẫn khi thêm mới
        }
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.Tag == null)
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa!");
                return;
            }
            int roomId = (int)this.Tag;

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa phòng này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                // 1. Xóa trong Database
                await _roomService.DeleteRoomAsync(roomId);

                // 2. Xóa trong RAM
                var roomToRemove = _allRoomsInRAM.FirstOrDefault(r => r.RoomId == roomId);
                if (roomToRemove != null)
                {
                    _allRoomsInRAM.Remove(roomToRemove);
                }

                // 3. Cập nhật lại Grid từ RAM
                dgvRooms.DataSource = null;
                dgvRooms.DataSource = _allRoomsInRAM;

                // Xóa trắng các ô nhập liệu
                btnClear_Click(null, null);
                MessageBox.Show("Đã xóa phòng!");
            }
        }


    }
}
