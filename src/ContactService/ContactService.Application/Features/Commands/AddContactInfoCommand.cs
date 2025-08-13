using ContactService.Application.DTOs;
using MediatR;
using System;

namespace ContactService.Application.Features.Commands
{
    public class AddContactInfoCommand: IRequest<ServiceResponse<Guid>>
    {
        public Guid PersonId { get; set; }
        public InfoTypeDto InfoType { get; set; }
        public string InfoContent { get; set; }
    }
}