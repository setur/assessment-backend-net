using ContactService.Application.Features.Commands;
using ContactService.Application.Features.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ContactService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PersonsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePerson([FromBody] CreatePersonCommand command)
        {
            var result = await _mediator.Send(command);
            return new ObjectResult(result) { StatusCode = result.StatusCode };
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPersons()
        {
            var result = await _mediator.Send(new GetAllPersonsQuery());
            return new ObjectResult(result) { StatusCode = result.StatusCode };
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPersonById(Guid id)
        {
            var result = await _mediator.Send(new GetPersonDetailQuery { Id = id });
            return new ObjectResult(result) { StatusCode = result.StatusCode };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePerson(Guid id)
        {
            var result = await _mediator.Send(new DeletePersonCommand { Id = id });
            return new ObjectResult(result) { StatusCode = result.StatusCode };
        }

        [HttpPost("{id}/contactinfo")]
        public async Task<IActionResult> AddContactInfo(Guid id, [FromBody] AddContactInfoCommand command)
        {
            command.PersonId = id;
            var result = await _mediator.Send(command);
            return new ObjectResult(result) { StatusCode = result.StatusCode };
        }

        [HttpDelete("{personId}/contactinfo/{contactInfoId}")]
        public async Task<IActionResult> RemoveContactInfo(Guid personId, Guid contactInfoId)
        {
            var command = new RemoveContactInfoCommand { PersonId = personId, ContactInfoId = contactInfoId };
            var result = await _mediator.Send(command);
            return new ObjectResult(result) { StatusCode = result.StatusCode };
        }
    }
}