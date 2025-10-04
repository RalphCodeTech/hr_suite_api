using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using static Utilities.SD;

namespace Application.Mobile.Reports
{
    public class GetApprovalBottlenecks
    {
        public class Query : IRequest<Result<ApprovalBottlenecksReportDto>>
        {
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<ApprovalBottlenecksReportDto>>
        {
            private readonly DataContext _context;
            public Handler(DataContext context) => _context = context;

            public async Task<Result<ApprovalBottlenecksReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var today = DateTime.UtcNow;

                var requestsQuery = _context.Requests
                    .Include(r => r.Profile)
                    .ThenInclude(p => p.Manager)
                    .Include(r => r.Profile.Department)
                    .AsQueryable();

                // Apply date filters if provided
                if (request.StartDate.HasValue)
                    requestsQuery = requestsQuery.Where(r => r.RequestDate >= request.StartDate.Value);
                if (request.EndDate.HasValue)
                    requestsQuery = requestsQuery.Where(r => r.RequestDate <= request.EndDate.Value);

                var requests = await requestsQuery.ToListAsync(cancellationToken);

                // HR pending requests
                var hrPendingRequests = requests.Where(r => r.HrStatusId == (int)RequestStatus.Pending).ToList();
                int hrPendingCount = hrPendingRequests.Count;

                double hrAverageApprovalTime = hrPendingRequests
                    .Where(r => r.HrResponseDate.HasValue)
                    .Select(r => (r.HrResponseDate.Value - r.RequestDate).TotalDays)
                    .DefaultIfEmpty(0)
                    .Average();

                // Manager bottlenecks
                var managerBottlenecks = requests
                    .Where(r => r.Profile.ManagerId.HasValue && r.ManagerStatusId == (int)RequestStatus.Pending && r.Profile.ManagerId != r.Profile.Id) // exclude HR acting as manager
                    .GroupBy(r => r.Profile.Manager)
                    .Select(g => new ManagerBottleneckDto
                    {
                        ManagerName = g.Key != null ? $"{g.Key.FirstName} {g.Key.LastName}" : "Unknown",
                        PendingCount = g.Count(),
                        AverageApprovalTime = g
                            .Where(r => r.ManagerResponseDate.HasValue)
                            .Select(r => (r.ManagerResponseDate.Value - r.RequestDate).TotalDays)
                            .DefaultIfEmpty(0)
                            .Average(),
                        RequestsOverSLA = g.Count(r => r.ManagerResponseDate.HasValue &&
                                                       (r.ManagerResponseDate.Value - r.RequestDate).TotalDays > 3),
                        Department = g.Key?.Department?.Name ?? "Unknown"
                    })
                    .ToList();

                var report = new ApprovalBottlenecksReportDto
                {
                    Managers = managerBottlenecks,
                    HRPendingCount = hrPendingCount,
                    HRAverageApprovalTime = hrAverageApprovalTime
                };

                return Result<ApprovalBottlenecksReportDto>.Success(report);
            }
        }
    }
}
