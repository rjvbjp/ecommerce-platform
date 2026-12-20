namespace UserService.Core.Entities;

public class ApplicationUser
{
    public Guid UserId { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Mobile { get; set; }
    public required string Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? City { get; set; }
    public required string Gender { get; set; }
}
