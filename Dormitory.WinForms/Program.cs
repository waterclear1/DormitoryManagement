using Dormitory.Data;
using Dormitory.Data.Repositories;
using Dormitory.Services.Implementations;
using Dormitory.Services.Interfaces;

namespace Dormitory.WinForms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            using (var context = new DormContext())
            {
                var unitOfWork = new UnitOfWork(context);

                // Khởi tạo các Service
                IRoomService roomService = new RoomService(unitOfWork);
                IStudentService studentService = new StudentService(unitOfWork);
                IContractService contractService = new ContractService(unitOfWork);

                // Chạy Form chính thay vì Form lẻ
                Application.Run(new FrmMain(roomService, studentService, contractService));
            }
        }
    }
}