using UserService.Core.Entities;

namespace UserService.Core.RepositoryContracts;

/// <summary>
/// Contract to be implemented by UsersRepository that contains data access logic of Users data store
/// </summary>
public interface IUsersRepository
{
    /// <summary>
    /// Method to add a user to the data store and return the added user
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    Task<bool> CreateUser(ApplicationUser user);
    /// <summary>
    /// Method to update a user to the data store and return the Updated user
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    Task<bool> UpdateUser(ApplicationUser user);
    /// <summary>
    /// Method to retrieve a user from the data store by their email
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    Task<ApplicationUser?> GetUserByEmail(string email);

    /// <summary>
    /// Method to retrieve  users from the data store
    /// </summary>
    /// <returns></returns>
    Task<IEnumerable<ApplicationUser>> GetUsers(int pageNumber, int pageSize, string sortBy, bool isDescending);


}
