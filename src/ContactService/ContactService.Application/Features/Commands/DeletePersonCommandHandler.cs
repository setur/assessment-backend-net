using ContactService.Application.DTOs;
using ContactService.Application.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace ContactService.Application.Features.Commands
{
    public class DeletePersonCommandHandler : IRequestHandler<DeletePersonCommand, ServiceResponse<NoContent>>
    {
        private readonly IPersonRepository _personRepository;

        public DeletePersonCommandHandler(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }

        public async Task<ServiceResponse<NoContent>> Handle(DeletePersonCommand request, CancellationToken cancellationToken)
        {
            var person = await _personRepository.GetByIdAsync(request.Id);
            if(person == null)
            {
                return ServiceResponse<NoContent>.Fail("Person not found", 404);
            }

            await _personRepository.DeleteAsync(person);
            return ServiceResponse<NoContent>.Success(204);
        }
    }
}