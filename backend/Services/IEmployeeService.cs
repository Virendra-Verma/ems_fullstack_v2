using Ems.Backend.Models;

namespace Ems.Backend.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAll();
        Task<Employee> Get(int id);
        Task<Employee> Create(Employee emp);
        Task<bool> Update(int id, Employee emp);
        Task<bool> Delete(int id);
    }
}
