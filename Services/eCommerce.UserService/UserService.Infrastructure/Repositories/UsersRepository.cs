using Dapper;
using UserService.Core.Entities;
using UserService.Core.RepositoryContracts;
using UserService.Infrastructure.DbContext;

namespace UserService.Infrastructure.Repositories;

public class UsersRepository : IUsersRepository
{
    private readonly DapperDbContext _dbContext;

    public UsersRepository(DapperDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> CreateUser(ApplicationUser user)
    {
        //Generate a new unique user ID for the user
        user.UserId = Guid.NewGuid();

        // SQL Query to insert user data into the "Users" table.
        string query = "INSERT INTO public.\"Users\"(\"UserId\", \"Email\", \"PasswordHash\",\"FirstName\",\"LastName\",\"Mobile\",\"Address1\",\"Address2\",\"City\", \"Gender\") " +
            "VALUES(@UserId, @Email, @PasswordHash, @FirstName, @LastName, @Mobile, @Address1, @Address2, @City, @Gender)";
       
        int rowCountAffected = await _dbContext.DbConnection.ExecuteAsync(query, user);

        return rowCountAffected > 0 ? true : false;
        
    }

    public async Task<ApplicationUser?> GetUserByEmail(string email)
    {
        //SQL query to select a user by Email
        string query = "SELECT * FROM public.\"Users\" WHERE \"Email\"=@Email";
        var parameters = new { Email = email };

        ApplicationUser? user = await _dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, parameters);

        return user;
    }

    public async Task<IEnumerable<ApplicationUser>> GetUsers(int pageNumber, int pageSize, string? sortBy, bool isDescending)
    {
        string query = "SELECT * FROM public.\"Users\" ORDER BY " + (sortBy ?? "UserId") + (isDescending ? " DESC" : " ASC") + " LIMIT @PageSize OFFSET @Offset";
        var parameters = new { PageSize = pageSize, Offset = (pageNumber - 1) * pageSize };
        var users = await _dbContext.DbConnection.QueryAsync<ApplicationUser>(query, parameters);
        return users;
    }

    public async Task<bool> UpdateUser(ApplicationUser user)
    {
        var sql = "UPDATE public.\"Users\" SET \"Email\" = @Email, \"PasswordHash\" = @PasswordHash, \"FirstName\" = @FirstName, \"LastName\" = @LastName, \"Mobile\" = @Mobile, \"Address1\" = @Address1, \"Address2\" = @Address2, \"City\" = @City, \"Gender\" = @Gender WHERE \"UserId\" = @UserId";
        var rowsAffected = await _dbContext.DbConnection.ExecuteAsync(sql, user);

        return rowsAffected > 0 ? true : false;

    }
}
