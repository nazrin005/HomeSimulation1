using HomeSimulation1.Areas.Admin.ViewModels.Position;
using HomeSimulation1.DAL;
using HomeSimulation1.Models;
using HomeSimulation1.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HomeSimulation1.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public EmployeeController(AppDbContext db,IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Employee> employees = await _db.Employees
                .Include(e => e.Position)
                .ToListAsync();
            return View(employees);
        }
        public IActionResult Create()
        {
            ViewBag.Positions=_db.Positions.ToList();   
            return View();  
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateEmployeeVM employeeVM)
        {
            ViewBag.Positions =await _db.Positions.ToListAsync();
            if (!ModelState.IsValid) return View(employeeVM);
            if (employeeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View();
            }
            if (employeeVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "Image can not exceed 2MB");
                return View();
            }
            if (!employeeVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "Image must be imageType");
                return View();
            }
            Employee employee = new Employee()
            {
              Name = employeeVM.Name,
              Surname = employeeVM.Surname,
              PositionId = employeeVM.PositionId,   
              ImageUrl= employeeVM.ImageFile.SaveImage(_env,"uploads/employees")
            };
            await _db.Employees.AddAsync(employee);
            await _db.SaveChangesAsync();   
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            Employee employee = await _db.Employees.FindAsync(id);
            employee.IsDeleted= true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            Employee employee = await _db.Employees.FindAsync(id);
            employee.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update (int id)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            Employee employee =await _db.Employees.FindAsync(id);
            UpdateEmployeeVM employeeVM = new UpdateEmployeeVM()
            {
                Id=employee.Id,
                Name=employee.Name,
                Surname=employee.Surname,
                ImageUrl=employee.ImageUrl,
                PositionId=employee.PositionId          
            };
            return View(employeeVM);    
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateEmployeeVM employeeVM)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            if (!ModelState.IsValid) return View(employeeVM);
            if(employeeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View();
            }
            if(employeeVM.ImageFile.Length > 2*1024*1024)
            {
                ModelState.AddModelError("ImageFile", "Image can not exceed 2MB");
                return View();
            }
            if (!employeeVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "Image must be imageType");
                return View();
            }

            Employee oldEmployee=await _db.Employees.FindAsync(employeeVM.Id);
            oldEmployee.Name= employeeVM.Name;
            oldEmployee.Surname= employeeVM.Surname;
            oldEmployee.PositionId= employeeVM.PositionId;
            oldEmployee.ImageUrl = employeeVM.ImageFile.SaveImage(_env, "uploads/employees");
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
