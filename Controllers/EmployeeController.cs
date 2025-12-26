using EmployeeManagementMVC.Data;
using EmployeeManagmentMVC.Models;
using Microsoft.AspNetCore.Mvc;

public class EmployeeController : Controller
{
    private readonly EmployeeDbContext _context;

    public EmployeeController(EmployeeDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View(_context.Employees.ToList());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Employee employee)
    {
        if (ModelState.IsValid)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(employee);
    }

    public IActionResult Edit(int id)
    {
        return View(_context.Employees.Find(id));
    }

    [HttpPost]
    public IActionResult Edit(Employee employee)
    {
        _context.Employees.Update(employee);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var employee = _context.Employees.Find(id);
        _context.Employees.Remove(employee);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}
