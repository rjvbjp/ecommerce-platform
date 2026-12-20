using Moq;
using UserService.Core.RepositoryContracts;
using UserService.Infrastructure.DbContext;
using UserService.Core.Entities;
using Dapper;
namespace UserService.Infrastructure.UnitTest;

public class UserServiceInfrastructureTest
{
    private readonly Mock<DapperDbContext> _dapperDbContextMock;
    private readonly Mock<IUsersRepository> _usersRepositoryMock;
    public UserServiceInfrastructureTest()
    {
        _dapperDbContextMock = new Mock<DapperDbContext>();
        _usersRepositoryMock = new Mock<IUsersRepository>();
    }
   

    [Fact]
    public async Task CreateUser_Pass()
    {
        // Arrange
        var appUser = CreateTestUser();
        _dapperDbContextMock.Setup(x => x.DbConnection.ExecuteAsync(It.IsAny<string>(),It.IsAny<object>())).ReturnsAsync(1);
        // Act
        var result = await _usersRepositoryMock.Object.CreateUser(appUser);

        // Assert
        Assert.True(result);
    }
      

    [Fact]
    public async Task CreateUser_Fail()
    {
        // Arrange
        var appUser = CreateTestUser();
        _dapperDbContextMock.Setup(x => x.DbConnection.ExecuteAsync(It.IsAny<string>(),It.IsAny<object>())).ReturnsAsync(0);
        // Act
        var result = await _usersRepositoryMock.Object.CreateUser(appUser);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetUserByEmail_Pass()
    {
        // Arrange
        var appUser = CreateTestUser();
        _dapperDbContextMock.Setup(x => x.DbConnection.QueryFirstOrDefaultAsync(It.IsAny<string>())).ReturnsAsync(appUser);
        // Act
        var result = await _usersRepositoryMock.Object.GetUserByEmail(appUser.Email);

        // Assert
        Assert.Equal<ApplicationUser>(appUser, result);
        _usersRepositoryMock.Verify(x => x.GetUserByEmail(appUser.Email), Times.Once);
    }

    [Fact]
    public async Task UpdateUser_Pass()
    {
        // Arrange
        var appUser = CreateTestUser();
        _dapperDbContextMock.Setup(x => x.DbConnection.ExecuteAsync(It.IsAny<string>(), It.IsAny<object>())).ReturnsAsync(1);
        // Act
        var result = await _usersRepositoryMock.Object.UpdateUser(appUser);

        // Assert
        Assert.True(result);
        //Verify() it checks that the UpdateUser method was called exactly once with the specified appUser parameter.
        _usersRepositoryMock.Verify(x => x.UpdateUser(appUser), Times.Once);
    }

    //[Fact]
    //public async Task GetAllUsers_Pass()
    //{
    //    // Arrange
    //    var appUser = CreateTestUser();
    //    _dapperDbContextMock.Setup(x => x.DbConnection.QueryAsync<ApplicationUser>(It.IsAny<string>())).ReturnsAsync(new List<ApplicationUser> { appUser });
    //    // Act
    //    var result = await _usersRepositoryMock.Object.GetUsers();

    //    // Assert
    //    Assert.NotEmpty(result);
    //}

    private ApplicationUser CreateTestUser()
    {
        return new ApplicationUser
        {
            UserId = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hashedpassword",
            FirstName = "John",
            LastName = "Doe",
            Address1 = "123 Main St",
            Gender = "Male"
        };
    }
}