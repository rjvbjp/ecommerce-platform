using AutoMapper;
using UserService.Core.DTO;
using UserService.Core.Entities;

namespace UserService.Core.Mappers;

public class ApplicationUserMappingProfile : Profile
{
    public ApplicationUserMappingProfile()
    {
        CreateMap<UserRequest, ApplicationUser>().ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
        CreateMap<ApplicationUser, UserResponse>();
    }
}
