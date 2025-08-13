using ContactService.Application.DTOs;
using ContactService.Application.Interfaces;
using ContactService.Domain.Entities;
using ContactService.Domain.Enum;
using MediatR;

namespace ContactService.Application.Features.Commands
{
    public class AddContactInfoCommandHandler : IRequestHandler<AddContactInfoCommand, ServiceResponse<Guid>>
    {
        private readonly IPersonRepository _personRepository;

        public AddContactInfoCommandHandler(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }

        public async Task<ServiceResponse<Guid>> Handle(AddContactInfoCommand request, CancellationToken cancellationToken)
        {
            var person = await _personRepository.GetPersonWithDetailsAsync(request.PersonId);
            if (person == null)
            {
                return ServiceResponse<Guid>.Fail("Person not found", 404);
            }

            var newContactInfo = new ContactInfo
            {
                Id = Guid.NewGuid(),
                PersonId = request.PersonId,
                InfoType = (InfoType)request.InfoType,
                InfoContent = request.InfoContent
            };

            person.ContactInfos.Add(newContactInfo);
            await _personRepository.UpdateAsync(person);

            return ServiceResponse<Guid>.Success(newContactInfo.Id, 201);
        }
    }
}