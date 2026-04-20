using Employee_App.Models;
using Employee_App.Repository;
namespace Employee_App.Service
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public List<Employee> GetEmployees()
        {
            return _repo.GetAll();
        }

        public Employee GetEmployee(int id)
        {
            return _repo.GetById(id);
        }

        public void Create(Employee emp)
        {
            _repo.Add(emp);
        }

        public void Edit(Employee emp)
        {
            _repo.Update(emp);
        }

        public void Remove(int id)
        {
            _repo.Delete(id);
        }
    }
}
