using ContactService.Application.DTOs;
using ContactService.Application.Interfaces;
using MediatR;

namespace ContactService.Application.Features.Commands
{
    public class RemoveContactInfoCommandHandler : IRequestHandler<RemoveContactInfoCommand, ServiceResponse<NoContent>>
    {
        private readonly IPersonRepository _personRepository;

        public RemoveContactInfoCommandHandler(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }

        public async Task<ServiceResponse<NoContent>> Handle(RemoveContactInfoCommand request, CancellationToken cancellationToken)
        {
            var person = await _personRepository.GetPersonWithDetailsAsync(request.PersonId);
            if (person == null)
            {
                return ServiceResponse<NoContent>.Fail("Person not found", 404);
            }

            var contactInfoToRemove = person.ContactInfos.FirstOrDefault(ci => ci.Id == request.ContactInfoId);
            if (contactInfoToRemove == null)
            {
                return ServiceResponse<NoContent>.Fail("Contact info not found", 404);
            }

            person.ContactInfos.Remove(contactInfoToRemove);
            await _personRepository.UpdateAsync(person);

            return ServiceResponse<NoContent>.Success(204);
        }
    }
}