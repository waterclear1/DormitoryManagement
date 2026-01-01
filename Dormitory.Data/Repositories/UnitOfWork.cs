using Dormitory.Domain.Entities;

namespace Dormitory.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DormContext _context;

        public IGenericRepositoryAsync<Room> Rooms { get; }
        public IGenericRepositoryAsync<Student> Students { get; }
        public IGenericRepositoryAsync<Contract> Contracts { get; }
        public IGenericRepositoryAsync<Payment> Payments { get; }

        public UnitOfWork(DormContext context)
        {
            _context = context;
            Rooms = new GenericRepositoryAsync<Room>(_context);
            Students = new GenericRepositoryAsync<Student>(_context);
            Contracts = new GenericRepositoryAsync<Contract>(_context);
            Payments = new GenericRepositoryAsync<Payment>(_context);
        }

        public DormContext Context => _context;

        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
