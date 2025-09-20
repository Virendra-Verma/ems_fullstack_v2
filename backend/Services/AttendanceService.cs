using Ems.Backend.Data;
using Ems.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Ems.Backend.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly AppDbContext _db;
        public AttendanceService(AppDbContext db) { _db = db; }

        public async Task<List<Attendance>> GetByEmployee(int employeeId) =>
            await _db.Attendance.Include(a => a.Employee).Where(a => a.EmployeeId == employeeId).ToListAsync();

        public async Task<Attendance> Mark(Attendance att)
        {
            var existing = await _db.Attendance.FirstOrDefaultAsync(a => a.EmployeeId == att.EmployeeId && a.Date.Date == att.Date.Date);
            if (existing != null)
            {
                existing.Status = att.Status;
                await _db.SaveChangesAsync();
                return existing;
            }
            _db.Attendance.Add(att);
            await _db.SaveChangesAsync();
            return att;
        }

        public async Task<List<Attendance>> GetByDateRange(DateTime from, DateTime to) =>
            await _db.Attendance.Include(a => a.Employee).Where(a => a.Date.Date >= from.Date && a.Date.Date <= to.Date).ToListAsync();
    }
}
