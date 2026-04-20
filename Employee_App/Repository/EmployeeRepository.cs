using Employee_App.Models;
using Employee_App.Repository;
namespace Employee_App.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private static List<Employee> empList = new List<Employee>();

        public List<Employee> GetAll()
        {
            return empList;
        }

        public Employee GetById(int id)
        {
            return empList.FirstOrDefault(e => e.Id == id);
        }

        public void Add(Employee emp)
        {
            emp.Id = empList.Count + 1;
            empList.Add(emp);
        }

        public void Update(Employee emp)
        {
            var existing = GetById(emp.Id);
            if (existing != null)
            {
                existing.Name = emp.Name;
                existing.Department = emp.Department;
                existing.Salary = emp.Salary;
            }
        }

        public void Delete(int id)
        {
            var emp = GetById(id);
            if (emp != null)
            {
                empList.Remove(emp);
            }
        }
    }
}
