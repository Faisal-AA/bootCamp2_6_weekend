using bootCamp2_6_weekend.Data;
using bootCamp2_6_weekend.Models;
using Microsoft.AspNetCore.Mvc;

namespace bootCamp2_6_weekend.Controllers
{
    public class EmployeesController : Controller  
    {
        private readonly AppDbContext _context;
        public EmployeesController(AppDbContext context) { _context = context; }


        public IActionResult Index()
        {
            IEnumerable<Employee> employees = _context.Employees.ToList();
            return View(employees);
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            IEnumerable<Employee> employees = _context.Employees.ToList();
            return Ok(employees);
        }


        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = _context.Employees.Find(id);
            return View(employee);
        }

        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            _context.Employees.Update(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var employee = _context.Employees.Find(id);
            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var employee = _context.Employees.Find(id);
            _context.Employees.Remove(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
