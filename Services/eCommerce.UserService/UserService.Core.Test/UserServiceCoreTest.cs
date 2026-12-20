using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using UserService.Core.DTO;
using UserService.Core.Entities;
using UserService.Core.RepositoryContracts;
using UserService.Core.ServiceContracts;
using UserService.Core.Services;

namespace UserService.Core.Test;

public class UserServiceCoreTests
{
    private readonly Mock<IUsersRepository> _usersRepositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<UsersService>> _loggerMock;

    private readonly Mock<ISecurityService> _securityServiceMock;
    private readonly UsersService _usersService;

    public UserServiceCoreTests()
    {
        _usersRepositoryMock = new Mock<IUsersRepository>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<UsersService>>();
        _securityServiceMock = new Mock<ISecurityService>();
        _usersService = new UsersService(_usersRepositoryMock.Object, _mapperMock.Object, _securityServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetUserByEmail_WhenUserExists_ReturnsUserResponse()
    {
        // Arrange
        string email = "test@example.com";
        var user = new ApplicationUser
        {
            UserId = Guid.NewGuid(),
            Email = email,
            FirstName = "Jhon",
            LastName = "Doe",
            Gender = "Male",
            Address1 = "123 Main St",
            PasswordHash = "hashedpassword",
        };
        var expectedResponse = new UserResponse
        {
            UserID = user.UserId,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Gender = user.Gender,
            Address1 = user.Address1
        };

        _usersRepositoryMock.Setup(repo => repo.GetUserByEmail(email))
            .ReturnsAsync(user);

        _mapperMock.Setup(mapper => mapper.Map<UserResponse>(user))
            .Returns(expectedResponse);

        // Act
        var result = await _usersService.GetUserByEmail(email);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(email, result.Email);
        Assert.Same(expectedResponse, result);

        _usersRepositoryMock.Verify(x => x.GetUserByEmail(email), Times.Once);

        _mapperMock.Verify(x => x.Map<UserResponse>(user), Times.Once);

    }

    [Fact]
    public async Task GetUserByEmail_WhenUserDoesNotExist_ReturnsNull()
    {
        // Arrange
        string email = "unknown@example.com";

        _usersRepositoryMock
            .Setup(x => x.GetUserByEmail(email))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _usersService.GetUserByEmail(email);

        // Assert
        Assert.Null(result);

        _usersRepositoryMock.Verify(x => x.GetUserByEmail(email), Times.Once);

        _mapperMock.Verify(x => x.Map<UserResponse>(It.IsAny<ApplicationUser>()), Times.Never);
    }

    [Fact]
    public async Task CreateUser_WhenCalled_ReturnsTrue()
    {
        // Arrange
        var userRequest = new UserRequest
        (
            UserId: Guid.NewGuid(),
            Email : "test@example.com",
            Password : "password",
            FirstName : "John",
            LastName : "Doe",
            Mobile : "1234567890",
            Address1 : "123 Main St",
            Address2 : "Apt 4B",
            City : "New York",
            Gender : GenderOptions.Male
        );

        var applicationUser = new ApplicationUser
        {
            Email = userRequest.Email,
            PasswordHash = userRequest.Password,
            FirstName = userRequest.FirstName,
            LastName = userRequest.LastName,
            Mobile = userRequest.Mobile,
            Address1 = userRequest.Address1,
            Address2 = userRequest.Address2,
            City = userRequest.City,
            Gender = userRequest.Gender.ToString()
        };
        _mapperMock.Setup(mapper => mapper.Map<ApplicationUser>(userRequest))
            .Returns(applicationUser);

        _usersRepositoryMock.Setup(repo => repo.CreateUser(applicationUser))
            .ReturnsAsync(true);

        // Act
        var result = await _usersService.CreateUser(userRequest);
        // Assert
        Assert.True(result);
        

    }
    [Fact]
    public async Task UpdateUser_WhenCalled_ReturnsTrue()
    {
        // Arrange
        var userRequest = new UserRequest
        (
            UserId: Guid.NewGuid(),
            Email: "test@example.com",
            Password: "password",
            FirstName: "John",
            LastName: "Doe",
            Mobile: "1234567890",
            Address1: "123 Main St",
            Address2: "Apt 4B",
            City: "New York",
            Gender: GenderOptions.Male
        );

        var applicationUser = new ApplicationUser
        {
            Email = userRequest.Email,
            PasswordHash = userRequest.Password,
            FirstName = userRequest.FirstName,
            LastName = userRequest.LastName,
            Mobile = userRequest.Mobile,
            Address1 = userRequest.Address1,
            Address2 = userRequest.Address2,
            City = userRequest.City,
            Gender = userRequest.Gender.ToString()
        };
        _mapperMock.Setup(mapper => mapper.Map<ApplicationUser>(userRequest))
            .Returns(applicationUser);

        _usersRepositoryMock.Setup(repo => repo.UpdateUser(applicationUser))
            .ReturnsAsync(true);

        // Act
        var result = await _usersService.UpdateUser(userRequest);
        // Assert
        Assert.True(result);


    }

    //[Fact]
    //public async Task GetAllUser_WhenCalled_ReturnsRecords()
    //{
    //    var user = new ApplicationUser
    //    {
    //        UserId = Guid.NewGuid(),
    //        Email = "test@example.com",
    //        FirstName = "Jhon",
    //        LastName = "Doe",
    //        Gender = "Male",
    //        Address1 = "123 Main St",
    //        PasswordHash = "hashedpassword",
    //    };
    //    IEnumerable<ApplicationUser> users = new List<ApplicationUser> { user };

    //    var expectedResponse = new UserResponse
    //    {
    //        UserID = user.UserId,
    //        Email = user.Email,
    //        FirstName = user.FirstName,
    //        LastName = user.LastName,
    //        Gender = user.Gender,
    //        Address1 = user.Address1
    //    };
    //    IEnumerable<UserResponse> usersResponse = new List<UserResponse> { expectedResponse };

    //    _mapperMock.Setup(mapper => mapper.Map<IEnumerable<UserResponse>>(users))
    //        .Returns(usersResponse);

    //    _usersRepositoryMock.Setup(repo => repo.GetUsers())
    //        .ReturnsAsync(users);
    //            // Act
    //    var result = await _usersService.GetUsers();
    //    // Assert

    //    _mapperMock.Verify(x => x.Map<IEnumerable<UserResponse>>(result), Times.Once);
    //    Assert.NotNull(result);

    //}
}       
        