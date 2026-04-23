namespace IT15_LabExam_Balmes.Models;

public class EmployeePayrollHistoryViewModel
{
    public Employee Employee { get; set; } = null!;

    public IReadOnlyList<Payroll> Payrolls { get; set; } = Array.Empty<Payroll>();
}