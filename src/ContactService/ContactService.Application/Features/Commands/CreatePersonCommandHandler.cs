using AutoMapper;
using ContactService.Application.DTOs;
using ContactService.Application.Interfaces;
using ContactService.Domain.Entities;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ContactService.Application.Features.Commands
{
    public class CreatePersonCommandHandler : IRequestHandler<CreatePersonCommand, ServiceResponse<Guid>>
    {
        private readonly IPersonRepository _personRepository;
        private readonly IMapper _mapper;

        public CreatePersonCommandHandler(IPersonRepository personRepository, IMapper mapper)
        {
            _personRepository = personRepository;
            _mapper = mapper;
        }

        public async Task<ServiceResponse<Guid>> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
        {
            var person = _mapper.Map<Person>(request);
            var newPerson = await _personRepository.AddAsync(person);
            return ServiceResponse<Guid>.Success(newPerson.Id, 201);
        }
    }
}

