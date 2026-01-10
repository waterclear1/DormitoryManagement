using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dormitory.Services.Interfaces
{
    public interface IContractService
    {
        Task<IEnumerable<Contract>> GetAllContractsAsync();
        // Hàm xử lý Transaction
        Task<string> CreateContractWithTransactionAsync(Contract contract);
    }
}
