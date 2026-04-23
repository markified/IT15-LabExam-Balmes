using IT15_LabExam_Balmes.Data;
using IT15_LabExam_Balmes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT15_LabExam_Balmes.Controllers;

public class EmployeesController(ApplicationDbContext context) : Controller
{
    private readonly ApplicationDbContext _context = context;
    private static readonly string[] PositionOptions =
    [
        "HR Officer",
        "Software Developer",
        "QA Analyst",
        "Accountant",
        "Payroll Specialist",
        "Team Lead",
        "Manager"
    ];

    private static readonly string[] DepartmentOptions =
    [
        "Human Resources",
        "IT",
        "Finance",
        "Operations",
        "Sales",
        "Marketing"
    ];

    public async Task<IActionResult> Index()
    {
        var employees = await _context.Employees
            .AsNoTracking()
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ToListAsync();

        return View(employees);
    }

    public IActionResult Create()
    {
        PopulateDropdownOptions();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FirstName,LastName,Position,Department,DailyRate")] Employee employee)
    {
        if (!ModelState.IsValid)
        {
            PopulateDropdownOptions(employee.Position, employee.Department);
            return View(employee);
        }

        _context.Add(employee);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var employee = await _context.Employees.FindAsync(id);
        if (employee is null)
        {
            return NotFound();
        }

        PopulateDropdownOptions(employee.Position, employee.Department);
        return View(employee);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("EmployeeId,FirstName,LastName,Position,Department,DailyRate")] Employee employee)
    {
        if (id != employee.EmployeeId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            PopulateDropdownOptions(employee.Position, employee.Department);
            return View(employee);
        }

        try
        {
            _context.Update(employee);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmployeeExists(employee.EmployeeId))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var employee = await _context.Employees
            .Include(e => e.Payrolls)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EmployeeId == id);

        if (employee is null)
        {
            return NotFound();
        }

        return View(employee);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee is not null)
        {
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool EmployeeExists(int id)
    {
        return _context.Employees.Any(e => e.EmployeeId == id);
    }

    private void PopulateDropdownOptions(string? selectedPosition = null, string? selectedDepartment = null)
    {
        ViewBag.PositionOptions = BuildSelectItems(PositionOptions, selectedPosition);
        ViewBag.DepartmentOptions = BuildSelectItems(DepartmentOptions, selectedDepartment);
    }

    private static List<SelectListItem> BuildSelectItems(IEnumerable<string> options, string? selectedValue)
    {
        var items = options
            .Select(option => new SelectListItem
            {
                Value = option,
                Text = option,
                Selected = string.Equals(option, selectedValue, StringComparison.OrdinalIgnoreCase)
            })
            .ToList();

        if (!string.IsNullOrWhiteSpace(selectedValue) &&
            !items.Any(item => string.Equals(item.Value, selectedValue, StringComparison.OrdinalIgnoreCase)))
        {
            items.Insert(0, new SelectListItem
            {
                Value = selectedValue,
                Text = selectedValue,
                Selected = true
            });
        }

        return items;
    }
}