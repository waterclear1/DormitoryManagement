using Dormitory.Domain.Entities;

namespace Dormitory.Data.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepositoryAsync<Room> Rooms { get; }
        IGenericRepositoryAsync<Student> Students { get; }
        IGenericRepositoryAsync<Contract> Contracts { get; }
        IGenericRepositoryAsync<Payment> Payments { get; }

        Task<int> SaveAsync();

        DormContext Context { get; } // expose context for transactions
    }
}
