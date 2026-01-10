using System.Collections.Generic;
using System.Diagnostics.Contracts;

namespace Dormitory.Domain.Entities
{
    public class Room
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = null!;
        public int Capacity { get; set; } // Sức chứa tối đa

        // THÊM DÒNG NÀY: Sĩ số hiện tại
        public int CurrentCapacity { get; set; } = 0;

        public decimal MonthlyPrice { get; set; }
        public RoomStatus Status { get; set; } = RoomStatus.Available;
        public string? Description { get; set; }

        public ICollection<Contract>? Contracts { get; set; } = new List<Contract>();
    }
}