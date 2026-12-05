using AutoMapper;
using DTOs;
using Entities;

namespace BL.MappingProfiles
{
    public class RentalMappingProfile : Profile
    {
        public RentalMappingProfile()
        {
            CreateMap<Rental, RentalDTO>()
                .ForMember(dest => dest.ReturnDate, opt => opt.MapFrom(src => src.EndDate))
                .ForMember(dest => dest.RentalDays, opt => opt.MapFrom(src => (src.EndDate - src.StartDate).Days));

            CreateMap<RentalDTO, Rental>()
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.ReturnDate));
        }
    }
}