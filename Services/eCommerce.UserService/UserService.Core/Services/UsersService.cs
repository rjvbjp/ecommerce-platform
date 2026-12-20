using AutoMapper;
using Microsoft.Extensions.Logging;
using UserService.Core.DTO;
using UserService.Core.Entities;
using UserService.Core.RepositoryContracts;
using UserService.Core.ServiceContracts;

namespace UserService.Core.Services;

public class UsersService : IUsersService
{
    private readonly IUsersRepository _usersRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UsersService> _logger;
    private readonly ISecurityService _securityService;
    public UsersService(IUsersRepository usersRepository, IMapper mapper, ISecurityService securityService, ILogger<UsersService> logger)
    {
        _usersRepository = usersRepository;
        _mapper = mapper;
        _logger = logger;
        _securityService = securityService;
    }
    public async Task<UserResponse?> GetUserByEmail(string email)
    {
        ApplicationUser? user = await _usersRepository.GetUserByEmail(email);

        if (user == null)
        {
            _logger.LogWarning("User not found for email: {Email}", email);
            return null;
        }

        return _mapper.Map<UserResponse>(user);
    }

    public async Task<bool> CreateUser(UserRequest registerRequest)
    {
        _logger.LogInformation("Creating user with email: {Email}", registerRequest.Email);
        ApplicationUser user = _mapper.Map<ApplicationUser>(registerRequest);
        user.PasswordHash = _securityService.HashPassword(registerRequest.Password);

        return await _usersRepository.CreateUser(user);
    }

    public async Task<IEnumerable<UserResponse>> GetUsers(PagedAndSortedRequest request)
    {
        IEnumerable<ApplicationUser> users = await _usersRepository.GetUsers(request.PageNumber, request.PageSize, request.SortBy, request.IsDescending);
        return _mapper.Map<IEnumerable<UserResponse>>(users);
    }

    public async Task<bool> UpdateUser(UserRequest request)
    {
        ApplicationUser user = _mapper.Map<ApplicationUser>(request);
        return await _usersRepository.UpdateUser(user);
    }
}
