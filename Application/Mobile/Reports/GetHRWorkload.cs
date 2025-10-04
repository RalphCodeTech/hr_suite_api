using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Reports
{
    public class GetHRWorkload
    {
        public class Query : IRequest<Result<HRWorkloadReportDto>>
        {
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<HRWorkloadReportDto>>
        {
            private readonly DataContext _context;
            public Handler(DataContext context) => _context = context;

            public async Task<Result<HRWorkloadReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var requestsQuery = _context.Requests
                    .Include(r => r.RequestType)
                    .AsQueryable();

                if (request.StartDate.HasValue)
                    requestsQuery = requestsQuery.Where(r => r.RequestDate >= request.StartDate.Value);
                if (request.EndDate.HasValue)
                    requestsQuery = requestsQuery.Where(r => r.RequestDate <= request.EndDate.Value);

                var requests = await requestsQuery.ToListAsync(cancellationToken);

                if (!requests.Any())
                {
                    return Result<HRWorkloadReportDto>.Success(new HRWorkloadReportDto
                    {
                        TotalRequestsProcessed = 0,
                        AverageProcessingTime = 0,
                        CurrentPendingCount = 0,
                        DailyWorkload = new List<DailyWorkloadDto>(),
                        ByRequestType = new List<RequestTypeWorkloadDto>()
                    });
                }

                // Requests processed by HR
                var hrProcessed = requests
                    .Where(r => r.HrResponseDate.HasValue)
                    .ToList();

                int totalProcessed = hrProcessed.Count;

                double avgProcessingTime = hrProcessed
                    .Select(r => (r.HrResponseDate.Value - r.RequestDate).TotalDays)
                    .DefaultIfEmpty(0)
                    .Average();

                // Current pending
                int pendingCount = requests.Count(r => r.HrResponseDate == null);

                // Daily workload (last 30 days)
                var last30Days = Enumerable.Range(0, 30)
                    .Select(i => DateTime.UtcNow.Date.AddDays(-i))
                    .ToList();

                var dailyWorkload = last30Days
                    .Select(d => new DailyWorkloadDto
                    {
                        Date = d,
                        RequestsProcessed = hrProcessed.Count(r => r.HrResponseDate.HasValue && r.HrResponseDate.Value.Date == d)
                    })
                    .OrderBy(d => d.Date)
                    .ToList();

                // By request type
                var byRequestType = hrProcessed
                    .GroupBy(r => r.RequestType.Name)
                    .Select(g => new RequestTypeWorkloadDto
                    {
                        RequestType = g.Key,
                        Count = g.Count(),
                        AverageProcessingTime = g
                            .Select(r => (r.HrResponseDate.Value - r.RequestDate).TotalDays)
                            .DefaultIfEmpty(0)
                            .Average()
                    })
                    .ToList();

                var report = new HRWorkloadReportDto
                {
                    TotalRequestsProcessed = totalProcessed,
                    AverageProcessingTime = avgProcessingTime,
                    CurrentPendingCount = pendingCount,
                    DailyWorkload = dailyWorkload,
                    ByRequestType = byRequestType
                };

                return Result<HRWorkloadReportDto>.Success(report);
            }
        }
    }
}
