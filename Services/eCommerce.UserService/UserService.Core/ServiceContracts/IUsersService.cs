using UserService.Core.DTO;

namespace UserService.Core.ServiceContracts;

/// <summary>
/// Contract for users service that contains use cases for users
/// </summary>
public interface IUsersService
{
    /// <summary>
    /// Method to handle user login use case and returns an AuthenticationResponse object that contains status of login
    /// </summary>
    /// <param name="loginRequest"></param>
    /// <returns></returns>
    Task<bool> CreateUser(UserRequest request);


    /// <summary>
    /// Get Single user by email
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    Task<UserResponse?> GetUserByEmail(string email);
    /// <summary>
    /// Method to handle get all users returns an object of IEnumerable<UserResponse> 
    /// </summary>
    /// <returns></returns>
    Task<IEnumerable<UserResponse>> GetUsers(PagedAndSortedRequest request);
    /// <summary>
    /// Update user and return bool
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<bool> UpdateUser(UserRequest request);

}
