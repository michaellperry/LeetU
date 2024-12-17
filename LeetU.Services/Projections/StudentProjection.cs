namespace LeetU.Services.Projections;

public class StudentProjection
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string DateOfBirth { get; set; } = "01/01/1970";
    public long Sex { get; set; }
    public AddressProjection Address { get; set; } = new AddressProjection();
}