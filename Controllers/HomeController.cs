using System.Diagnostics;
using IT15_LabExam_Balmes.Data;
using Microsoft.AspNetCore.Mvc;
using IT15_LabExam_Balmes.Models;
using Microsoft.EntityFrameworkCore;

namespace IT15_LabExam_Balmes.Controllers;

public class HomeController(ApplicationDbContext context) : Controller
{
    private readonly ApplicationDbContext _context = context;

    public async Task<IActionResult> Index()
    {
        var dashboard = new DashboardViewModel
        {
            EmployeeCount = await _context.Employees.CountAsync(),
            PayrollCount = await _context.Payrolls.CountAsync(),
            TotalGrossPay = await _context.Payrolls.SumAsync(p => (decimal?)p.GrossPay) ?? 0,
            TotalNetPay = await _context.Payrolls.SumAsync(p => (decimal?)p.NetPay) ?? 0
        };

        return View(dashboard);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
