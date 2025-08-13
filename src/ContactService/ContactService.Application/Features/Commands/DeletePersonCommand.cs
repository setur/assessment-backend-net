using ContactService.Application.DTOs;
using MediatR;
using System;

namespace ContactService.Application.Features.Commands
{
    public class DeletePersonCommand : IRequest<ServiceResponse<NoContent>>
    {
        public Guid Id { get; set; }
    }
}
