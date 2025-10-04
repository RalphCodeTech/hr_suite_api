using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Reports
{
    public class GetLeaveBalanceSummary
    {
        public class Query : IRequest<Result<LeaveBalanceSummaryReportDto>>
        {
        }

        public class Handler : IRequestHandler<Query, Result<LeaveBalanceSummaryReportDto>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<Result<LeaveBalanceSummaryReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var employees = _context.Profiles;

                var totalEmployees = await employees.CountAsync(cancellationToken);
                if (totalEmployees == 0)
                {
                    return Result<LeaveBalanceSummaryReportDto>.Success(new LeaveBalanceSummaryReportDto());
                }

                var totalAnnualLeave = await employees.SumAsync(e => e.LeaveBalance, cancellationToken);
                var totalSickLeave = await employees.SumAsync(e => e.SickBalance, cancellationToken);

                var avgAnnualLeave = await employees.AverageAsync(e => e.LeaveBalance, cancellationToken);
                var avgSickLeave = await employees.AverageAsync(e => e.SickBalance, cancellationToken);

                var lowBalanceCount = await employees.CountAsync(e => e.LeaveBalance + e.SickBalance < 5, cancellationToken);
                var highBalanceCount = await employees.CountAsync(e => e.LeaveBalance + e.SickBalance > 50, cancellationToken);

                var byDepartment = await employees
                    .GroupBy(e => e.Department)
                    .Select(g => new DepartmentLeaveBalanceDto
                    {
                        Department = g.Key.Name,
                        AverageAnnualLeave = (double)g.Average(e => e.LeaveBalance),
                        AverageSickLeave = (double)g.Average(e => e.SickBalance),
                        EmployeeCount = g.Count()
                    })
                    .ToListAsync(cancellationToken);

                var dto = new LeaveBalanceSummaryReportDto
                {
                    TotalAnnualLeaveBalance = (double)totalAnnualLeave,
                    TotalSickLeaveBalance = (double)totalSickLeave,
                    AverageAnnualLeavePerEmployee = (double)avgAnnualLeave,
                    AverageSickLeavePerEmployee = (double)avgSickLeave,
                    EmployeesWithLowBalance = lowBalanceCount,
                    EmployeesWithHighBalance = highBalanceCount,
                    ByDepartment = byDepartment
                };

                return Result<LeaveBalanceSummaryReportDto>.Success(dto);
            }
        }
    }
}
