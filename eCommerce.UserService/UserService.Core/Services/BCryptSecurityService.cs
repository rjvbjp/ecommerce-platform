
using UserService.Core.ServiceContracts;

namespace UserService.Core.Services;

public class BCryptSecurityService : ISecurityService
{
    public string HashPassword(string password)
         => BCrypt.Net.BCrypt.HashPassword(password);

    public bool VerifyPassword(string password, string passwordHash)
        => BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
