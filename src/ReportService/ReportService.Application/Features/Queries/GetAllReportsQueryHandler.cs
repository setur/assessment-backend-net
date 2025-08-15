using AutoMapper;
using MediatR;
using ReportService.Application.DTOs;
using ReportService.Application.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ReportService.Application.Features.Queries
{
    public class GetAllReportsQueryHandler : IRequestHandler<GetAllReportsQuery, ServiceResponse<List<ReportDto>>>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;

        public GetAllReportsQueryHandler(IReportRepository reportRepository, IMapper mapper)
        {
            _reportRepository = reportRepository;
            _mapper = mapper;
        }
        
        public async Task<ServiceResponse<List<ReportDto>>> Handle(GetAllReportsQuery request, CancellationToken cancellationToken)
        {
            var reports = await _reportRepository.GetAllAsync();
            var reportDtos = _mapper.Map<List<ReportDto>>(reports);
            return ServiceResponse<List<ReportDto>>.Success(reportDtos, 200);
        }
    }
}
