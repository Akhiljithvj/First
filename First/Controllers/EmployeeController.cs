using First.Models;
using Microsoft.AspNetCore.Mvc;

namespace First.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeRepository _employeeRepository;
        public EmployeeController(EmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpGet]
        public IActionResult List()
        {
            var employees = _employeeRepository.GetAll();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var employee = _employeeRepository.Get(id);
            if(employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            _employeeRepository.AddEmployee(employee);
            TempData["Success"] = "Employee created successfully";
            return RedirectToAction("List");
        }

        [HttpPost]
        public IActionResult Update(Employee employee)
        {
            _employeeRepository.UpdateEmployee(employee);
            TempData["Success"] = "Employee updated successfully";
            return RedirectToAction("List");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _employeeRepository.Delete(id);
            TempData["Success"] = "Employee deleted successfully";
            return RedirectToAction("List");
        }
    }
}
