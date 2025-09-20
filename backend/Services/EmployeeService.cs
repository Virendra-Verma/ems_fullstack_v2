using Ems.Backend.Data;
using Ems.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Ems.Backend.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _db;
        public EmployeeService(AppDbContext db) { _db = db; }

        public async Task<List<Employee>> GetAll() => await _db.Employees.ToListAsync();
        public async Task<Employee> Get(int id) => await _db.Employees.FindAsync(id);
        public async Task<Employee> Create(Employee emp)
        {
            _db.Employees.Add(emp);
            await _db.SaveChangesAsync();
            return emp;
        }
        public async Task<bool> Update(int id, Employee emp)
        {
            var e = await _db.Employees.FindAsync(id);
            if (e == null) return false;
            e.FirstName = emp.FirstName;
            e.LastName = emp.LastName;
            e.Email = emp.Email;
            e.Department = emp.Department;
            e.DateOfJoining = emp.DateOfJoining;
            e.Role = emp.Role;
            e.Salary = emp.Salary;
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<bool> Delete(int id)
        {
            var e = await _db.Employees.FindAsync(id);
            if (e == null) return false;
            _db.Employees.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
