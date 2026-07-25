namespace WebAppApi.Domain.Entities;

public sealed class Employee
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? LastModifiedDate { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Position { get; set; }

    public string? Department { get; set; }

    public required string EmailAddress { get; set; }

    public int? DepartmentId { get; set; }

    public Department? DepartmentEntity { get; set; }
}
