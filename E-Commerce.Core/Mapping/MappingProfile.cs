using AutoMapper;
using E_Commerce.Core.Dtos;
using E_Commerce.Core.Entities;

namespace E_Commerce.Core.Mapping;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ApplicationUser, AuthResponse>();
    }

}

