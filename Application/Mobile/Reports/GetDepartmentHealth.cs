using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Reports
{
    public class GetDepartmentHealth
    {
        public class Query : IRequest<Result<DepartmentHealthReportDto>>
        {
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<DepartmentHealthReportDto>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<Result<DepartmentHealthReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var departments = await _context.Departments.ToListAsync(cancellationToken);

                var report = new DepartmentHealthReportDto
                {
                    Departments = new List<DepartmentHealthDto>()
                };

                foreach (var dept in departments)
                {
                    var employees = _context.Profiles.Where(e => e.DepartmentId == dept.Id);

                    var headcount = await employees.CountAsync(cancellationToken);

                    var terminations = await employees
                        .Where(e => e.ContractTerminationDate.HasValue &&
                                    (!request.StartDate.HasValue || e.ContractTerminationDate.Value >= request.StartDate))
                        .CountAsync(cancellationToken);

                    double turnoverRate = headcount == 0 ? 0 : (terminations * 100.0 / headcount);

                    // Average leave balance
                    double avgLeaveBalance = (double)(headcount == 0
                        ? 0
                        : await employees.AverageAsync(e => e.LeaveBalance + e.SickBalance, cancellationToken));

                    // Request volume in period
                    var requests = _context.Requests
                        .Where(r => r.Profile.DepartmentId == dept.Id);

                    if (request.StartDate.HasValue)
                        requests = requests.Where(r => r.CreatedDate >= request.StartDate.Value);
                    if (request.EndDate.HasValue)
                        requests = requests.Where(r => r.CreatedDate <= request.EndDate.Value);

                    int requestVolume = await requests.CountAsync(cancellationToken);

                    // Health score (simple weighted formula, 0-100)
                    int healthScore = (int)(
                        50 * (1 - turnoverRate / 100.0) +   // less turnover = higher score
                        30 * Math.Min(avgLeaveBalance / 20.0, 1) +  // average leave balance (cap at 20 days)
                        20 * (requestVolume == 0 ? 1 : Math.Min(10.0 / requestVolume, 1)) // fewer pending requests = better
                    );

                    // Health status based on score
                    string healthStatus = healthScore >= 70 ? "Healthy" :
                                          healthScore >= 40 ? "Warning" : "Critical";

                    report.Departments.Add(new DepartmentHealthDto
                    {
                        Department = dept.Name,
                        HealthScore = healthScore,
                        TurnoverRate = turnoverRate,
                        AverageLeaveBalance = avgLeaveBalance,
                        RequestVolume = requestVolume,
                        HealthStatus = healthStatus
                    });
                }

                return Result<DepartmentHealthReportDto>.Success(report);
            }
        }
    }
}