using Dormitory.Data.Repositories;
using Dormitory.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dormitory.Domain.Entities;
namespace Dormitory.Services.Implementations
{
    public class ContractService : IContractService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ContractService(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }

        public async Task<string> CreateContractWithTransactionAsync(Contract contract)
        {
            using (var transaction = await _unitOfWork.Context.Database.BeginTransactionAsync())
            {
                try
                {
                    var room = await _unitOfWork.Rooms.GetByIdAsync(contract.RoomId);
                    if (room == null) return "Phòng không tồn tại!";

                    // Kiểm tra dựa trên thuộc tính vừa thêm
                    if (room.CurrentCapacity >= room.Capacity) return "Phòng đã đầy!";

                    await _unitOfWork.Contracts.InsertAsync(contract);

                    // Cập nhật sĩ số
                    room.CurrentCapacity++;
            
                    _unitOfWork.Rooms.Update(room);

                    await _unitOfWork.SaveAsync();
                    await transaction.CommitAsync();
                    return "Thành công";
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return "Lỗi: " + ex.Message;
                }
            }
        }

        public async Task<IEnumerable<Contract>> GetAllContractsAsync()
        {
            // Tối ưu: Lấy thêm dữ liệu Student và Room để hiển thị tên/số phòng
            return await _unitOfWork.Contracts.GetAllAsync(includeProperties: "Student,Room");
        }
    }
}
