

using Moq;
using System.Net;
using System.Net.Http.Json;
using UserService.Core.DTO;
using UserService.Core.ServiceContracts;

namespace UserService.API.IntegrationTest;

public class UserControllerIntegrationTests
{
    private readonly Mock<IUsersService> _usersServiceMock;

    public UserControllerIntegrationTests()
    {
        _usersServiceMock = new Mock<IUsersService>();
    }

    [Fact]
    public async Task Register_WhenUserCreated_ReturnsOk()
    {
        // Arrange
        _usersServiceMock.Setup(x => x.CreateUser(It.IsAny<UserRequest>())).ReturnsAsync(true);

        using var factory = new CustomWebApplicationFactory(_usersServiceMock.Object);

        var client = factory.CreateClient();
        
        var request = new UserRequest(Guid.NewGuid(),
            "test@example.com",
            "Password123!",
            "John",
            "Doe",
            "1234567890",
            "123 Main Street",
            null,
            "New York",
            GenderOptions.Male
        );

        // Act
        var response = await client.PostAsJsonAsync("/api/user/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadAsStringAsync();

        Assert.Equal("User created successfully.", result);

        _usersServiceMock.Verify(x => x.CreateUser(It.IsAny<UserRequest>()),Times.Once);
    }

    [Fact]
    public async Task Register_WhenUserCreationFails_ReturnsBadRequest()
    {
        // Arrange
        _usersServiceMock.Setup(x => x.CreateUser(It.IsAny<UserRequest>())).ReturnsAsync(false);

        using var factory =  new CustomWebApplicationFactory(_usersServiceMock.Object);

        var client = factory.CreateClient();

        var request = new UserRequest(
            UserId: Guid.NewGuid(),
            Email: "test@example.com",
            Password: "Password123!",
            FirstName: "John",
            LastName: "Doe",
            Mobile: "1234567890",
            Address1: "123 Main Street",
            Address2: null,
            City: "New York",
            Gender: GenderOptions.Male
        );

        // Act
        var response = await client.PostAsJsonAsync("/api/user/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var result = await response.Content.ReadAsStringAsync();

        Assert.Equal("Unable to create user.", result);
    }

    [Fact]
    public async Task Register_WhenRequestBodyIsNull_ReturnsBadRequest()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory(_usersServiceMock.Object);

        var client = factory.CreateClient();

        // Act
        var response = await client.PostAsync("/api/user/register", new StringContent("null",System.Text.Encoding.UTF8,"application/json"));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_User_By_Email_ReturnsOk()
    {
        // Arrange
        var userResponse = new UserResponse(
            UserID: Guid.NewGuid(),
            Email: "test@example.com",
            FirstName: "John",
            LastName: "Doe",
            Password: "Password123!",
            Mobile: "1234567890",
            Address1: "123 Main Street",
            Address2: null,
            City: "New York",
            Gender: GenderOptions.Male.ToString()
        );
        string email = "test@example.com";
        _usersServiceMock.Setup(x => x.GetUserByEmail(email)).ReturnsAsync(userResponse);

        using var factory = new CustomWebApplicationFactory(_usersServiceMock.Object);

        var client = factory.CreateClient();

        var response = await client.GetAsync($"api/user/getbyemail/{email}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        _usersServiceMock.Verify(x => x.GetUserByEmail(email), Times.Once);
    }

    [Fact]
    public async Task Get_User_By_Email_ReturnsNULL()
    {
        // Arrange
       
        string email = "test@example.com";
        _usersServiceMock.Setup(x => x.GetUserByEmail(email)).ReturnsAsync((UserResponse?)null);

        using var factory = new CustomWebApplicationFactory(_usersServiceMock.Object);

        var client = factory.CreateClient();

        var response = await client.GetAsync($"api/user/getbyemail/{email}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        _usersServiceMock.Verify(x => x.GetUserByEmail(email), Times.Once);
    }

    [Fact]
    public async Task UpdateUser_ReturnsOk()
    {
        // Arrange
        var userRequest = new UserRequest(
            UserId: Guid.NewGuid(),
            Email: "test@example.com",
            FirstName: "John",
            LastName: "Doe",
            Password: "Password123!",
            Mobile: "1234567890",
            Address1: "123 Main Street",
            Address2: null,
            City: "New York",
            Gender: GenderOptions.Male
        );
       
        _usersServiceMock.Setup(x => x.UpdateUser(It.IsAny<UserRequest>())).ReturnsAsync(true);

        using var factory = new CustomWebApplicationFactory(_usersServiceMock.Object);

        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync($"api/user/update", userRequest);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadAsStringAsync();
        Assert.Equal("User updated successfully.", result);
        _usersServiceMock.Verify(x => x.UpdateUser(It.IsAny<UserRequest>()), Times.Once);
    }

    [Fact]
    public async Task UpdateUser_ReturnsFailed()
    {
        // Arrange
        var userRequest = new UserRequest(
            UserId: Guid.NewGuid(),
            Email: "test@example.com",
            FirstName: "John",
            LastName: "Doe",
            Password: "Password123!",
            Mobile: "1234567890",
            Address1: "123 Main Street",
            Address2: null,
            City: "New York",
            Gender: GenderOptions.Male
        );

        _usersServiceMock.Setup(x => x.UpdateUser(It.IsAny<UserRequest>())).ReturnsAsync(false);

        using var factory = new CustomWebApplicationFactory(_usersServiceMock.Object);

        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync($"api/user/update", userRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var result = await response.Content.ReadAsStringAsync();
        Assert.Equal("Failed to update user.", result);
        _usersServiceMock.Verify(x => x.UpdateUser(It.IsAny<UserRequest>()), Times.Once);
    }

    //[Fact]
    //public async Task GetAllUserReturns_Ok()
    //{
    //    // Arrange

    //    var userResponse = new UserResponse(
    //        UserID: Guid.NewGuid(),
    //        Email: "test@example.com",
    //        FirstName: "John",
    //        LastName: "Doe",
    //        Password: "Password123!",
    //        Mobile: "1234567890",
    //        Address1: "123 Main Street",
    //        Address2: null,
    //        City: "New York",
    //        Gender: GenderOptions.Male.ToString()
    //    );
    //    var usersList = new List<UserResponse> { userResponse };
    //    _usersServiceMock.Setup(x => x.GetUsers()).ReturnsAsync(usersList);

    //    using var factory = new CustomWebApplicationFactory(_usersServiceMock.Object);

    //    var client = factory.CreateClient();

    //    var response = await client.GetAsync($"api/user/getall");

    //    // Assert
    //    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    //    _usersServiceMock.Verify(x => x.GetUsers(), Times.Once);
    //}
}