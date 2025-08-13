using ContactService.Application.DTOs;
using MediatR;
using System;

namespace ContactService.Application.Features.Queries
{
    public class GetPersonDetailQuery : IRequest<ServiceResponse<PersonDetailDto>>
    {
        public Guid Id { get; set; }
    }
}