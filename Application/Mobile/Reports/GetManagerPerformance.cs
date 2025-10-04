using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using static Utilities.SD;

namespace Application.Mobile.Reports
{
    public class GetManagerPerformance
    {
        public class Query : IRequest<Result<ManagerPerformanceReportDto>>
        {
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<ManagerPerformanceReportDto>>
        {
            private readonly DataContext _context;
            public Handler(DataContext context) => _context = context;

            public async Task<Result<ManagerPerformanceReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                // Get all managers
                var managers = await _context.Profiles
                    .Where(p => p.IsActive && _context.Profiles.Any(e => e.ManagerId == p.Id))
                    .Include(p => p.Department)
                    .ToListAsync(cancellationToken);

                var managerReport = new List<ManagerPerformanceDto>();

                foreach (var manager in managers)
                {
                    // Team members
                    var team = await _context.Profiles
                        .Where(e => e.ManagerId == manager.Id && e.IsActive)
                        .ToListAsync(cancellationToken);

                    int teamSize = team.Count;

                    // Requests processed by this manager
                    var requestsQuery = _context.Requests
                        .Where(r => r.Profile.ManagerId == manager.Id);

                    if (request.StartDate.HasValue)
                        requestsQuery = requestsQuery.Where(r => r.RequestDate >= request.StartDate.Value);
                    if (request.EndDate.HasValue)
                        requestsQuery = requestsQuery.Where(r => r.RequestDate <= request.EndDate.Value);

                    var requests = await requestsQuery.ToListAsync(cancellationToken);

                    int requestsProcessed = requests.Count;

                    // Average approval time (manager)
                    var avgApprovalTime = requests
                        .Where(r => r.ManagerResponseDate.HasValue)
                        .Select(r => (r.ManagerResponseDate.Value - r.RequestDate).TotalDays)
                        .DefaultIfEmpty(0)
                        .Average();

                    // Team average leave balance
                    double teamAvgLeaveBalance = team.Any()
                        ? team.Average(e => (double)(e.LeaveBalance + e.SickBalance))
                        : 0;

                    // Approval rate
                    double approvalRate = requestsProcessed == 0
                        ? 0
                        : requests.Count(r => r.ManagerStatusId == (int)RequestStatus.Accepted) * 100.0 / requestsProcessed;

                    // Performance score (example formula)
                    int performanceScore = (int)Math.Round(
                        0.4 * approvalRate +                // 40%: approval rate
                        0.3 * (avgApprovalTime > 0 ? Math.Max(0, 3 - avgApprovalTime) / 3 * 100 : 100) + // 30%: fast approval
                        0.3 * (teamAvgLeaveBalance < 10 ? 100 : Math.Max(0, 20 - teamAvgLeaveBalance) / 20 * 100) // 30%: leave balance healthy
                    );

                    managerReport.Add(new ManagerPerformanceDto
                    {
                        ManagerName = $"{manager.FirstName} {manager.LastName}",
                        TeamSize = teamSize,
                        RequestsProcessed = requestsProcessed,
                        AverageApprovalTime = avgApprovalTime,
                        TeamAverageLeaveBalance = teamAvgLeaveBalance,
                        ApprovalRate = approvalRate,
                        PerformanceScore = Math.Min(100, Math.Max(0, performanceScore)),
                        Department = manager.Department?.Name ?? "Unknown"
                    });
                }

                return Result<ManagerPerformanceReportDto>.Success(new ManagerPerformanceReportDto
                {
                    Managers = managerReport
                });
            }
        }
    }
}
