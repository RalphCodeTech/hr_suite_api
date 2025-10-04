using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using static Utilities.SD;

namespace Application.Mobile.Reports
{
    public class GetRequestTypeBreakdown
    {
        public class Query : IRequest<Result<RequestTypeBreakdownReportDto>>
        {
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<RequestTypeBreakdownReportDto>>
        {
            private readonly DataContext _context;
            public Handler(DataContext context) => _context = context;

            public async Task<Result<RequestTypeBreakdownReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var query = _context.Requests
                    .Include(r => r.RequestType)
                    .Include(r => r.Profile)
                    .AsQueryable();

                // Apply date filters
                if (request.StartDate.HasValue)
                    query = query.Where(r => r.RequestDate >= request.StartDate.Value);
                if (request.EndDate.HasValue)
                    query = query.Where(r => r.RequestDate <= request.EndDate.Value);

                var requests = await query.ToListAsync(cancellationToken);

                if (!requests.Any())
                {
                    return Result<RequestTypeBreakdownReportDto>.Success(new RequestTypeBreakdownReportDto
                    {
                        TotalRequests = 0,
                        ByType = new List<RequestTypeStatDto>()
                    });
                }

                int totalRequests = requests.Count;

                var byType = requests
                    .GroupBy(r => r.RequestType.Name)
                    .Select(g =>
                    {
                        var count = g.Count();
                        var totalDays = g
                            .Select(r =>
                            {
                                var end = r.HrResponseDate ?? r.ManagerResponseDate;
                                return end.HasValue ? (end.Value - r.RequestDate).TotalDays : 0;
                            })
                            .DefaultIfEmpty(0)
                            .Sum();

                        var approvedCount = g.Count(r => r.ManagerStatusId == (int)RequestStatus.Accepted || r.HrStatusId == (int)RequestStatus.Accepted);
                        var approvalRate = count == 0 ? 0 : (double)approvedCount * 100 / count;

                        return new RequestTypeStatDto
                        {
                            RequestType = g.Key,
                            Count = count,
                            Percentage = (double)count * 100 / totalRequests,
                            TotalDays = totalDays,
                            ApprovalRate = approvalRate
                        };
                    })
                    .ToList();

                var report = new RequestTypeBreakdownReportDto
                {
                    TotalRequests = totalRequests,
                    ByType = byType
                };

                return Result<RequestTypeBreakdownReportDto>.Success(report);
            }
        }
    }
}
