using ContactService.Application.DTOs;
using MediatR;
using System.Collections.Generic;

namespace ContactService.Application.Features.Queries
{
    public class GetAllPersonsQuery : IRequest<ServiceResponse<List<PersonDto>>>
    {
        
    }
}