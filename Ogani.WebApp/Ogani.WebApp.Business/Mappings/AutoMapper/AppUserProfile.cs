using AutoMapper;
using Ogani.WebApp.DTOs.AppUserDTO;
using Ogani.WebApp.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.Business.Mappings.AutoMapper
{
    public class AppUserProfile : Profile
    {
        public AppUserProfile()
        {
            CreateMap<AppUser, AppUserReadDTO>()
                .ForMember(dest => dest.IsLocked, opt => opt.MapFrom(src => src.LockoutEnd != null && src.LockoutEnd.Value > DateTimeOffset.UtcNow))
                .ForMember(dest => dest.Roles, opt => opt.Ignore());

            CreateMap<AppUser, AppUserDetailReadDTO>()
                .IncludeBase<AppUser, AppUserReadDTO>();
        }
    }
}
