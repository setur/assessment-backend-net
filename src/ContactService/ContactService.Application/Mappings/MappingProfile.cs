using AutoMapper;
using ContactService.Application.DTOs;
using ContactService.Application.Features.Commands;
using ContactService.Domain.Entities;

namespace ContactService.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Person, PersonDto>().ReverseMap();
            CreateMap<Person, PersonDetailDto>().ReverseMap();
            CreateMap<ContactInfo, ContactInfoDto>().ReverseMap();
            CreateMap<CreatePersonCommand, Person>();
        }
    }
}