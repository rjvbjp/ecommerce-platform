using AutoMapper;
using UserService.Core.DTO;
using UserService.Core.Entities;
using UserService.Core.RepositoryContracts;
using UserService.Core.ServiceContracts;

namespace UserService.Core.Services;

public class UsersService : IUsersService
{
    private readonly IUsersRepository _usersRepository;
    private readonly IMapper _mapper;
    public UsersService(IUsersRepository usersRepository, IMapper mapper)
    {
        _usersRepository = usersRepository;
        _mapper = mapper;
    }
    public async Task<UserResponse?> GetUserByEmail(string email)
    {
        ApplicationUser? user = await _usersRepository.GetUserByEmail(email);

        if (user == null)
        {
            return null;
        }

        return _mapper.Map<UserResponse>(user);
    }

    public async Task<bool> CreateUser(UserRequest registerRequest)
    {
        // Create a new ApplicationUser object from RegisterRequest
        
        ApplicationUser user = _mapper.Map<ApplicationUser>(registerRequest);

        return await _usersRepository.CreateUser(user);
    }

    public async Task<IEnumerable<UserResponse>> GetUsers()
    {
        IEnumerable<ApplicationUser> users = await _usersRepository.GetUsers();
        return _mapper.Map<IEnumerable<UserResponse>>(users);
    }

    public async Task<bool> UpdateUser(UserRequest request)
    {
        ApplicationUser user = _mapper.Map<ApplicationUser>(request);
        return await _usersRepository.UpdateUser(user);
    }
}
