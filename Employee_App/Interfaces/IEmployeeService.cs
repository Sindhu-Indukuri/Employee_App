using Employee_App.Models;

namespace Employee_App.Interfaces
{
    public interface IEmployeeService
    {
        List<Employee> GetEmployees();
        Employee GetEmployee(int id);
        void Create(Employee emp);
        void Edit(Employee emp);
        void Remove(int id);
    }
}
