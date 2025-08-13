using MediatR;
using System;

namespace ContactService.Application.Features.Commands
{
    public class CreatePersonCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Company { get; set; }
    }
}