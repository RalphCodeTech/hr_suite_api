using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Reports
{
    public class GetTotalPayrollCost
    {
        public class Query : IRequest<Result<TotalPayrollCostReportDto>>
        {
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<TotalPayrollCostReportDto>>
        {
            private readonly DataContext _context;
            public Handler(DataContext context) => _context = context;

            public async Task<Result<TotalPayrollCostReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var payrollQuery = _context.SalaryStatements.AsQueryable();

                // Apply optional date filtering
                if (request.StartDate.HasValue)
                    payrollQuery = payrollQuery.Where(p => p.Date.ToDateTime(TimeOnly.MinValue) >= request.StartDate.Value);
                if (request.EndDate.HasValue)
                    payrollQuery = payrollQuery.Where(p => p.Date.ToDateTime(TimeOnly.MinValue) <= request.EndDate.Value);

                // Aggregate totals
                var totalSalaryUSD = await payrollQuery.SumAsync(p => p.SalaryUSD, cancellationToken);
                var totalAllowances = await payrollQuery.SumAsync(p => p.Transportation + p.ExpenseLivingConditions + p.FamilyAllownces, cancellationToken);
                var totalExpenses = totalSalaryUSD + totalAllowances;
                var netPayroll = totalSalaryUSD + totalAllowances;

                // By Department
                var byDepartment = await payrollQuery
                    .Include(p => p.AppUser)
                    .ThenInclude(u => u.Profile)
                    .GroupBy(p => p.AppUser.Profile.Department)
                    .Select(g => new PayrollCostByDepartmentDto
                    {
                        Department = g.Key != null ? g.Key.Name : "Unknown",
                        TotalUSD = g.Sum(x => x.SalaryUSD),
                        TotalAllowances = g.Sum(x => x.Transportation + x.ExpenseLivingConditions + x.FamilyAllownces),
                        EmployeeCount = g.Select(x => x.AppUserId).Distinct().Count()
                    })
                    .ToListAsync(cancellationToken);

                // Monthly trend for last 12 months
                var now = DateTime.UtcNow;
                var monthlyTrend = new List<MonthlyPayrollDto>();
                double? lastMonthTotal = null;
                double momChange = 0;

                for (int i = 11; i >= 0; i--)
                {
                    var monthStart = new DateTime(now.Year, now.Month, 1).AddMonths(-i);
                    var monthEnd = monthStart.AddMonths(1).AddTicks(-1);

                    var monthStartDateOnly = DateOnly.FromDateTime(monthStart);
                    var monthEndDateOnly = DateOnly.FromDateTime(monthEnd);

                    var monthlyCost = await _context.SalaryStatements
                        .Where(p => p.Date >= monthStartDateOnly && p.Date <= monthEndDateOnly)
                        .SumAsync(
                            p => p.SalaryUSD + p.Transportation + p.ExpenseLivingConditions + p.FamilyAllownces,
                            cancellationToken
                        );

                    monthlyTrend.Add(new MonthlyPayrollDto
                    {
                        Month = monthStart.ToString("yyyy-MM"),
                        TotalCost = monthlyCost
                    });

                    // Capture MoM using the last two months
                    if (i == 1) lastMonthTotal = monthlyCost;  // previous month
                    if (i == 0 && lastMonthTotal.HasValue && lastMonthTotal.Value != 0)
                    {
                        momChange = ((monthlyCost - lastMonthTotal.Value) / lastMonthTotal.Value) * 100;
                    }
                }

                var report = new TotalPayrollCostReportDto
                {
                    TotalSalaryUSD = totalSalaryUSD,
                    TotalAllowances = totalAllowances,
                    TotalExpenses = totalExpenses,
                    NetPayroll = netPayroll,
                    ByDepartment = byDepartment,
                    MonthOverMonthChange = momChange,
                    MonthlyTrend = monthlyTrend
                };

                return Result<TotalPayrollCostReportDto>.Success(report);
            }

        }
    }
}
