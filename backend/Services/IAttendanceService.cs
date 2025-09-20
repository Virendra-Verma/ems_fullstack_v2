using Ems.Backend.Models;

namespace Ems.Backend.Services
{
    public interface IAttendanceService
    {
        Task<List<Attendance>> GetByEmployee(int employeeId);
        Task<Attendance> Mark(Attendance att);
        Task<List<Attendance>> GetByDateRange(DateTime from, DateTime to);
    }
}
