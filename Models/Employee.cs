using System.ComponentModel.DataAnnotations;

namespace IT15_LabExam_Balmes.Models;

public class Employee
{
    public int EmployeeId { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Position { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Department { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "1000000")]
    [Display(Name = "Daily Rate")]
    public decimal DailyRate { get; set; }

    public ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();

    public string FullName => $"{FirstName} {LastName}";
}