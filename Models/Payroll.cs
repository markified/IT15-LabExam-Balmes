using System.ComponentModel.DataAnnotations;

namespace IT15_LabExam_Balmes.Models;

public class Payroll
{
    public int PayrollId { get; set; }

    [Required]
    [Display(Name = "Employee")]
    public int EmployeeId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Payroll Date")]
    public DateTime Date { get; set; } = DateTime.Today;

    [Range(typeof(decimal), "0", "31")]
    [Display(Name = "Days Worked")]
    public decimal DaysWorked { get; set; }

    [Range(typeof(decimal), "0", "1000000")]
    public decimal Deduction { get; set; }

    [Display(Name = "Gross Pay")]
    public decimal GrossPay { get; set; }

    [Display(Name = "Net Pay")]
    public decimal NetPay { get; set; }

    public Employee? Employee { get; set; }
}