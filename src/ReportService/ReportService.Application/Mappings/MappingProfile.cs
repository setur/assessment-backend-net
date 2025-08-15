using AutoMapper;
using ReportService.Application.DTOs;
using ReportService.Application.Events;
using ReportService.Domain.Entities;

namespace ReportService.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Report, ReportDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
            CreateMap<Report, ReportDetailResponseDto>()
                 .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
            CreateMap<ReportDetail, ReportDetailItemDto>();
            CreateMap<ReportDetailDto, ReportDetail>();
        }
    }
}