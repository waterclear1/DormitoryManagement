using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dormitory.Domain.Entities; // THÊM
namespace Dormitory.Services.Interfaces
{
    public interface IContractService
    {
        Task<IEnumerable<Contract>> GetAllContractsAsync();
        // Hàm xử lý Transaction
        Task<string> CreateContractWithTransactionAsync(Contract contract);
    }
}
