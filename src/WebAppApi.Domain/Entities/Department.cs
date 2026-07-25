namespace WebAppApi.Domain.Entities;

public sealed class Department
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public ICollection<Employee> Employees { get; set; } = [];
}
