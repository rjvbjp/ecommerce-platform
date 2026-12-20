namespace UserService.Core.ServiceContracts;

public interface ISecurityService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}
