using AutoMapper;
using Demo.DAL.Models;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace Demo.PL.MappingProfiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Employee,EmployeeViewModel>().ReverseMap();
            CreateMap<Employee, EmployeeDeleteViewModel>().ReverseMap();
            CreateMap<AppUser, UserViewModel>()
                .ForMember(d => d.FName, o => o.MapFrom(s => s.FirstName))
                .ForMember(d => d.LName, o => o.MapFrom(s => s.LastName)).ReverseMap();
            CreateMap<IdentityRole, RoleViewModel>()
                .ForMember(d => d.RoleName, o => o.MapFrom(s => s.Name)).ReverseMap();
            //CreateMap<Product, ProductToReturnDto>()
            //    .ForMember(x => x.ProductBrand, y => y.MapFrom(z => z.ProductBrand.Name))
            //    .ForMember(x => x.ProductType, y => y.MapFrom(z => z.ProductType.Name))
            //    .ForMember(d => d.PictureUrl, o => o.MapFrom<ProductPictureUrlResolver>());






        }
    }

}
