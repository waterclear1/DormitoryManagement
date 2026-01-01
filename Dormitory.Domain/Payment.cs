using System;

namespace Dormitory.Domain.Entities
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int ContractId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? Note { get; set; }

        public Contract Contract { get; set; } = null!;
    }
}
