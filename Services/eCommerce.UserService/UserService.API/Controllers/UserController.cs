using BuildingBlock.Contracts.Responses;
using FluentValidation;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using UserService.Core.DTO;
using UserService.Core.ServiceContracts;
using static System.Net.WebRequestMethods;

namespace UserService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUsersService _usersService;
        private readonly ILogger<UserController> _logger;
        private readonly IValidator<UserRequest> _validator;

        public UserController(IUsersService usersService, ILogger<UserController> logger, IValidator<UserRequest> validator)
        {
            _usersService = usersService;
            _logger = logger;
            _validator = validator;
        }

        [HttpPost("register")] //POST api/user/register
        public async Task<IActionResult> Register(UserRequest registerRequest)
        {
            //Check for invalid registerRequest
            if (registerRequest == null)
            {
                _logger.LogWarning("Invalid registration data provided.");  
                return BadRequest("Invalid registration data");
            }
            await _validator.ValidateAndThrowAsync(registerRequest);
            //Call the UsersService to handle registration
            var result = await _usersService.CreateUser(registerRequest);

            if (!result)
            {
                _logger.LogWarning("Failed to create user.{email}", registerRequest.Email);
                return BadRequest("Unable to create user.");
            }

            return Ok("User created successfully.");
        }

        [HttpGet("getbyemail")] //GET api/user/getbyemail
        public async Task<IActionResult> GetUserByEmail(string email)
        {
            //Call the UsersService to handle the request
            var user = await _usersService.GetUserByEmail(email);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            return Ok(user);
        }
        [HttpPost("update")] //POST api/user/update
        public async Task<IActionResult> UpdateUser(UserRequest request)
        {
            if (request == null)
            {
                _logger.LogWarning("Invalid user data provided.");
                return BadRequest("Invalid user data");
            }
            await _validator.ValidateAndThrowAsync(request);
            var result = await _usersService.UpdateUser(request);

            if (!result)
            {
                _logger.LogWarning("Failed to update user with email: {Email}", request.Email);
                return BadRequest("Failed to update user.");
            }

            return Ok("User updated successfully.");
        }

        [HttpGet("getall")] //GET api/user/getall
        public async Task<IActionResult> GetUsers(PagedAndSortedRequest request)
        {
            var users = await _usersService.GetUsers(request);
            var response = PagedResponse<UserResponse>.Create(users, 10, request.PageNumber, request.PageSize);
            return Ok(ResponseMapper.MapSuccess(response));
        }
    }
}   

    

