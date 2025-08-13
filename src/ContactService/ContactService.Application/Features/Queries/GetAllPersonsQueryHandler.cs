using AutoMapper;
using ContactService.Application.DTOs;
using ContactService.Application.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ContactService.Application.Features.Queries
{
    public class GetAllPersonsQueryHandler : IRequestHandler<GetAllPersonsQuery, ServiceResponse<List<PersonDto>>>
    {
        private readonly IPersonRepository _personRepository;
        private readonly IMapper _mapper;

        public GetAllPersonsQueryHandler(IPersonRepository personRepository, IMapper mapper)
        {
            _personRepository = personRepository;
            _mapper = mapper;
        }

        public async Task<ServiceResponse<List<PersonDto>>> Handle(GetAllPersonsQuery request, CancellationToken cancellationToken)
        {
            var persons = await _personRepository.GetAllAsync();
            var personDtos = _mapper.Map<List<PersonDto>>(persons);
            return ServiceResponse<List<PersonDto>>.Success(personDtos, 200);
        }
    }
}