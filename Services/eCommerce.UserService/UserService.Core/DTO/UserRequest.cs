namespace UserService.Core.DTO;

public record UserRequest(Guid? UserId,
                                string Email,
                                string Password,
                                string FirstName,
                                string LastName,
                                string? Mobile,
                                string Address1,
                                string? Address2,
                                string? City,
                                GenderOptions Gender);
