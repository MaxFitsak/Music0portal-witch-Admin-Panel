using Application.DTOs;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapping;

public class MaksymMusicProfile : Profile
{
    public MaksymMusicProfile()
    {
        CreateMap<AuthDTO, User>()
            .ForMember(dest => dest.Password, opt => opt.Ignore());

        CreateMap<User, AuthenticatedUserDto>();
        CreateMap<User, UserAdminDto>();
        CreateMap<Genre, GenreDto>();
        CreateMap<Track, TrackDto>();
    }
}
