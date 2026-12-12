using AutoMapper;
using BLL.DTOs;
using UI.Contracts.Game;
using UI.Contracts.User;

namespace UI.MapperProfile
{
    public class ReqResToDtoProfile : Profile
    {
        public ReqResToDtoProfile()
        {
            CreateMap<RegisterRequest, RegisterDTO>().ReverseMap();
            CreateMap<LoginResponce, LoginResponceDTO>().ReverseMap();
            CreateMap<LoginRequest, LoginDTO>().ReverseMap();
            CreateMap<UserProfileResponce, UserProfileDTO>().ReverseMap();
            CreateMap<GameResponce, GameResponceDTO>().ReverseMap();
            CreateMap<GameCreateRequest, GameCreateDTO>().ReverseMap();
        }
    }
}
