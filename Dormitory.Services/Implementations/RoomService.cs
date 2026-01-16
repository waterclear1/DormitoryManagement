using Dormitory.Data.Repositories;
using Dormitory.Domain.Entities;
using Dormitory.Services.Interfaces;

namespace Dormitory.Services.Implementations
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoomService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            // Lấy toàn bộ danh sách phòng từ DAL
            return await _unitOfWork.Rooms.GetAllAsync();
        }

        public async Task AddRoomAsync(Room room)
        {
            await _unitOfWork.Rooms.InsertAsync(room); // Gọi DAL thêm vào bộ nhớ đệm
            await _unitOfWork.SaveAsync(); // Gọi DAL lưu vào Database
        }

        // PHẦN SỬA LỖI: Triển khai UpdateRoomAsync
        public async Task UpdateRoomAsync(Room room)
        {
            _unitOfWork.Rooms.Update(room); // Đánh dấu bản ghi đã thay đổi
            await _unitOfWork.SaveAsync(); // Cập nhật vào Database
        }

        // PHẦN SỬA LỖI: Triển khai DeleteRoomAsync
        public async Task DeleteRoomAsync(int id)
        {
            await _unitOfWork.Rooms.DeleteAsync(id); // Xóa bản ghi theo ID
            await _unitOfWork.SaveAsync(); // Xác nhận xóa trong Database
        }
    }
}