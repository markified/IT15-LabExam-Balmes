using IT15_LabExam_Balmes.Data;
using IT15_LabExam_Balmes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT15_LabExam_Balmes.Controllers;

public class PayrollsController(ApplicationDbContext context) : Controller
{
    private readonly ApplicationDbContext _context = context;

    public async Task<IActionResult> Index(int? employeeId)
    {
        var query = _context.Payrolls
            .AsNoTracking()
            .Include(p => p.Employee)
            .AsQueryable();

        if (employeeId.HasValue)
        {
            query = query.Where(p => p.EmployeeId == employeeId.Value);
        }

        var payrolls = await query
            .OrderByDescending(p => p.Date)
            .ThenByDescending(p => p.PayrollId)
            .ToListAsync();

        ViewData["EmployeeFilter"] = await BuildEmployeeSelectListAsync(employeeId);
        ViewData["SelectedEmployeeId"] = employeeId;

        return View(payrolls);
    }

    public async Task<IActionResult> Create(int? employeeId)
    {
        if (!await _context.Employees.AnyAsync())
        {
            TempData["ErrorMessage"] = "Add at least one employee before creating payroll records.";
            return RedirectToAction("Create", "Employees");
        }

        await PopulateEmployeesDropDownListAsync(employeeId);

        return View(new Payroll
        {
            Date = DateTime.Today,
            EmployeeId = employeeId ?? 0
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EmployeeId,Date,DaysWorked,Deduction")] Payroll payroll)
    {
        if (!ModelState.IsValid)
        {
            await PopulateEmployeesDropDownListAsync(payroll.EmployeeId);
            return View(payroll);
        }

        if (!await TryCalculatePayrollAsync(payroll))
        {
            await PopulateEmployeesDropDownListAsync(payroll.EmployeeId);
            return View(payroll);
        }

        _context.Add(payroll);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { employeeId = payroll.EmployeeId });
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var payroll = await _context.Payrolls.FindAsync(id);
        if (payroll is null)
        {
            return NotFound();
        }

        await PopulateEmployeesDropDownListAsync(payroll.EmployeeId);
        return View(payroll);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("PayrollId,EmployeeId,Date,DaysWorked,Deduction")] Payroll payroll)
    {
        if (id != payroll.PayrollId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await PopulateEmployeesDropDownListAsync(payroll.EmployeeId);
            return View(payroll);
        }

        if (!await TryCalculatePayrollAsync(payroll))
        {
            await PopulateEmployeesDropDownListAsync(payroll.EmployeeId);
            return View(payroll);
        }

        try
        {
            _context.Update(payroll);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PayrollExists(payroll.PayrollId))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index), new { employeeId = payroll.EmployeeId });
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var payroll = await _context.Payrolls
            .AsNoTracking()
            .Include(p => p.Employee)
            .FirstOrDefaultAsync(p => p.PayrollId == id);

        if (payroll is null)
        {
            return NotFound();
        }

        return View(payroll);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var payroll = await _context.Payrolls.FindAsync(id);
        if (payroll is not null)
        {
            var employeeId = payroll.EmployeeId;

            _context.Payrolls.Remove(payroll);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { employeeId });
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> History(int employeeId)
    {
        var employee = await _context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

        if (employee is null)
        {
            return NotFound();
        }

        var payrolls = await _context.Payrolls
            .AsNoTracking()
            .Where(p => p.EmployeeId == employeeId)
            .OrderByDescending(p => p.Date)
            .ThenByDescending(p => p.PayrollId)
            .ToListAsync();

        var viewModel = new EmployeePayrollHistoryViewModel
        {
            Employee = employee,
            Payrolls = payrolls
        };

        return View(viewModel);
    }

    private async Task<bool> TryCalculatePayrollAsync(Payroll payroll)
    {
        var employee = await _context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EmployeeId == payroll.EmployeeId);

        if (employee is null)
        {
            ModelState.AddModelError(nameof(Payroll.EmployeeId), "Selected employee does not exist.");
            return false;
        }

        payroll.GrossPay = payroll.DaysWorked * employee.DailyRate;
        payroll.NetPay = payroll.GrossPay - payroll.Deduction;

        if (payroll.NetPay < 0)
        {
            ModelState.AddModelError(nameof(Payroll.Deduction), "Deduction cannot exceed gross pay.");
            return false;
        }

        return true;
    }

    private async Task PopulateEmployeesDropDownListAsync(int? selectedEmployeeId = null)
    {
        ViewData["EmployeeId"] = await BuildEmployeeSelectListAsync(selectedEmployeeId);
    }

    private async Task<SelectList> BuildEmployeeSelectListAsync(int? selectedEmployeeId = null)
    {
        var employees = await _context.Employees
            .AsNoTracking()
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .Select(e => new
            {
                e.EmployeeId,
                FullName = e.LastName + ", " + e.FirstName
            })
            .ToListAsync();

        return new SelectList(employees, "EmployeeId", "FullName", selectedEmployeeId);
    }

    private bool PayrollExists(int id)
    {
        return _context.Payrolls.Any(p => p.PayrollId == id);
    }
}