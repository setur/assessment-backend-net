using AutoMapper;
using MediatR;
using ReportService.Application.DTOs;
using ReportService.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace ReportService.Application.Features.Queries
{
    public class GetReportDetailQueryHandler : IRequestHandler<GetReportDetailQuery, ServiceResponse<ReportDetailResponseDto>>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;

        public GetReportDetailQueryHandler(IReportRepository reportRepository, IMapper mapper)
        {
            _reportRepository = reportRepository;
            _mapper = mapper;
        }

        public async Task<ServiceResponse<ReportDetailResponseDto>> Handle(GetReportDetailQuery request, CancellationToken cancellationToken)
        {
            var report = await _reportRepository.GetReportWithDetailsAsync(request.Id);
            if (report == null)
            {
                return ServiceResponse<ReportDetailResponseDto>.Fail("Report not found", 404);
            }
            var reportDto = _mapper.Map<ReportDetailResponseDto>(report);
            return ServiceResponse<ReportDetailResponseDto>.Success(reportDto, 200);
        }
    }
}
