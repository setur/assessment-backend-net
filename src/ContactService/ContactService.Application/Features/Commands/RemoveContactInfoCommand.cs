using ContactService.Application.DTOs;
using MediatR;
using System;

namespace ContactService.Application.Features.Commands
{
    public class RemoveContactInfoCommand : IRequest<ServiceResponse<NoContent>>
    {
        public Guid PersonId { get; set; }
        public Guid ContactInfoId { get; set; }
    }
}