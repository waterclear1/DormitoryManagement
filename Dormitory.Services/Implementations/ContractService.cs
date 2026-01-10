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
            // Bắt đầu giao dịch từ Context của UnitOfWork
            using (var transaction = await _unitOfWork.Context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Bước 1: Kiểm tra phòng còn chỗ không
                    var room = await _unitOfWork.Rooms.GetByIdAsync(contract.RoomId);
                    if (room == null) return "Phòng không tồn tại!";
                    if (room.CurrentCapacity >= room.Capacity) return "Phòng đã đầy!";

                    // Bước 2: Thêm hợp đồng mới
                    await _unitOfWork.Contracts.InsertAsync(contract);

                    // Bước 3: Cập nhật sĩ số phòng (Tăng lên 1)
                    room.CurrentCapacity++;
                    _unitOfWork.Rooms.Update(room);

                    // Bước 4: Lưu tất cả vào DB
                    await _unitOfWork.SaveAsync();

                    // Bước 5: Xác nhận thành công (Commit)
                    await transaction.CommitAsync();
                    return "Thành công";
                }
                catch (Exception ex)
                {
                    // Nếu có bất kỳ lỗi nào, hủy bỏ toàn bộ (Rollback)
                    await transaction.RollbackAsync();
                    return "Lỗi: " + ex.Message;
                }
            }
        }

        public async Task<IEnumerable<Contract>> GetAllContractsAsync()
            => await _unitOfWork.Contracts.GetAllAsync();
    }
}
