using AutoMapper;
using ContactService.Application.DTOs;
using ContactService.Application.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace ContactService.Application.Features.Queries
{
    public class GetPersonDetailQueryHandler : IRequestHandler<GetPersonDetailQuery, ServiceResponse<PersonDetailDto>>
    {
        private readonly IPersonRepository _personRepository;
        private readonly IMapper _mapper;

        public GetPersonDetailQueryHandler(IPersonRepository personRepository, IMapper mapper)
        {
            _personRepository = personRepository;
            _mapper = mapper;
        }

        public async Task<ServiceResponse<PersonDetailDto>> Handle(GetPersonDetailQuery request, CancellationToken cancellationToken)
        {
            var person = await _personRepository.GetPersonWithDetailsAsync(request.Id);
            if (person == null)
            {
                return ServiceResponse<PersonDetailDto>.Fail("Person not found", 404);
            }
            var personDto = _mapper.Map<PersonDetailDto>(person);
            return ServiceResponse<PersonDetailDto>.Success(personDto, 200);
        }
    }
}
