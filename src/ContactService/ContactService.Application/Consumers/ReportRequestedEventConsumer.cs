using ContactService.Application.DTOs;
using ContactService.Application.Events;
using ContactService.Application.Interfaces;
using ContactService.Domain.Entities;
using ContactService.Domain.Enum;
using MassTransit;
using System.Linq;
using System.Threading.Tasks;

namespace ContactService.Application.Consumers
{
    public class ReportRequestedEventConsumer : IConsumer<ReportRequestedEvent>
    {
        private readonly IPersonRepository _personRepository;
        private readonly IPublishEndpoint _publishEndpoint;

        public ReportRequestedEventConsumer(IPersonRepository personRepository, IPublishEndpoint publishEndpoint)
        {
            _personRepository = personRepository;
            _publishEndpoint = publishEndpoint;
        }

        public async Task Consume(ConsumeContext<ReportRequestedEvent> context)
        {
            var persons = await _personRepository.GetAllAsync();

            var reportDetails = persons
                .SelectMany(p => p.ContactInfos)
                .Where(c => c.InfoType == InfoType.Location && !string.IsNullOrEmpty(c.InfoContent))
                .GroupBy(c => c.InfoContent)
                .Select(g => new ReportDetailDto
                {
                    Location = g.Key,
                    PersonCount = g.Select(c => c.PersonId).Distinct().Count(),
                    PhoneNumberCount = persons
                        .Where(p => g.Select(ci => ci.PersonId).Contains(p.Id))
                        .SelectMany(p => p.ContactInfos)
                        .Count(ci => ci.InfoType == InfoType.PhoneNumber)
                }).ToList();

            await _publishEndpoint.Publish(new ReportCompletedEvent
            {
                ReportId = context.Message.ReportId,
                Details = reportDetails
            });
        }
    }
}
