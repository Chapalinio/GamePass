using AutoMapper;
using BLL.DTOs;
using Domain.Entities;

namespace BLL.MapperProfile
{
    public class DtoToEntotyProfile : Profile
    {
        public DtoToEntotyProfile()
        {
            CreateMap<RegisterDTO, User>().ReverseMap();
            CreateMap<UserProfileDTO, User>().ReverseMap();
            CreateMap<GameResponceDTO, Game>().ReverseMap();
            CreateMap<GameCreateDTO, Game>().ReverseMap();
        }
    }
}
