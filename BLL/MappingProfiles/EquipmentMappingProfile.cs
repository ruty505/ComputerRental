using AutoMapper;
using DTOs;
using Entities;

namespace BL.MappingProfiles
{
    public class EquipmentMappingProfile : Profile
    {
        public EquipmentMappingProfile()
        {
            CreateMap<Equipment, EquipmentDTO>()
                .ForMember(dest => dest.PricePerDay, opt => opt.MapFrom(src => src.DailyPrice))
                .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.Name + " - " + src.Category));

            CreateMap<EquipmentDTO, Equipment>()
                .ForMember(dest => dest.DailyPrice, opt => opt.MapFrom(src => src.PricePerDay));
        }
    }
}