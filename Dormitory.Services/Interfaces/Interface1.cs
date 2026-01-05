using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dormitory.Domain.Entities;
namespace Dormitory.Services.Interfaces
{
    public interface IRoomService
    {
        // 2. Thêm các phương thức vào giữa hai dấu ngoặc nhọn này
        Task<IEnumerable<Room>> GetAllRoomsAsync();
        Task AddRoomAsync(Room room);
        Task UpdateRoomAsync(Room room);
        Task DeleteRoomAsync(int id);
    }
}
