using Dormitory.Data;
using Dormitory.Data.Repositories;
using Dormitory.Services.Implementations;
using Dormitory.Services.Interfaces;

namespace Dormitory.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Khởi tạo Context và UnitOfWork (DAL)
            var context = new Dormitory.Data.DormContext();
            var unitOfWork = new Dormitory.Data.Repositories.UnitOfWork(context);

            // 2. Khởi tạo Service (BLL)
            Dormitory.Services.Interfaces.IRoomService roomService =
                new Dormitory.Services.Implementations.RoomService(unitOfWork);

            // 3. Chạy FrmRoom thay vì Form1
            Application.Run(new FrmRoom(roomService));
        }
    }
}