using MediatR;
using System;
using ContactService.Application.DTOs;

namespace ContactService.Application.Features.Commands
{
    public class CreatePersonCommand : IRequest<ServiceResponse<Guid>>
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
    }
}
