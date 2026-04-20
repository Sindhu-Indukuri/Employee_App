using Employee_App.Models;
using Microsoft.AspNetCore.Mvc;
using Employee_App.Service;
namespace Employee_App.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(_service.GetEmployees());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            _service.Create(emp);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            return View(_service.GetEmployee(id));
        }

        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            _service.Edit(emp);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _service.Remove(id);
            return RedirectToAction("Index");
        }
    }
}
