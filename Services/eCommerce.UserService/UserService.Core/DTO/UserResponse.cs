namespace UserService.Core.DTO;

public record UserResponse(Guid UserID,
                                 string Email,
                                 string FirstName, 
                                 string LastName,
                                 string Address1,
                                 string Password,
                                 string? Address2,
                                 string? City,
                                 string Mobile,
                                 string? Gender)
{
    public UserResponse() : this(default, default, default, default,default, default, default, default, default, default)
    {
    }

}

