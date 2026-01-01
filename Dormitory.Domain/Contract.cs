using System;

namespace Dormitory.Domain.Entities
{
    public class Contract
    {
        public int ContractId { get; set; }
        public int StudentId { get; set; }
        public int RoomId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyFee { get; set; }
        public string Status { get; set; } = "Active"; // Active/Terminated

        // Navigation
        public Student Student { get; set; } = null!;
        public Room Room { get; set; } = null!;
        public ICollection<Payment>? Payments { get; set; } = new List<Payment>();
    }
}
