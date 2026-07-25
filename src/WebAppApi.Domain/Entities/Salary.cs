namespace WebAppApi.Domain.Entities;

public sealed class Salary
{
    public int SalaryBandId { get; set; }

    public decimal MinSalary { get; set; }

    public decimal MaxSalary { get; set; }
}
