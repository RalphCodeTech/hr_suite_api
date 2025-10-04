using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Reports
{
    public class GetExecutiveDashboard
    {
        public class Query : IRequest<Result<ExecutiveDashboardDto>> { }

        public class Handler : IRequestHandler<Query, Result<ExecutiveDashboardDto>>
        {
            private readonly DataContext _context;
            private const double LowLeaveThreshold = 5.0; // Example threshold
            private const int DaysForUrgentRequests = 7;

            public Handler(DataContext context) => _context = context;

            public async Task<Result<ExecutiveDashboardDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var today = DateTime.UtcNow.Date;
                var lastMonth = today.AddMonths(-1);

                // -----------------------------
                // HEADCOUNT
                // -----------------------------
                var totalHeadcount = await _context.Profiles.CountAsync(p => p.IsActive, cancellationToken);
                var lastMonthHeadcount = await _context.Profiles.CountAsync(p => p.IsActive && p.ContractStartDate <= lastMonth, cancellationToken);
                int momHeadcountChange = totalHeadcount - lastMonthHeadcount;

                // -----------------------------
                // PAYROLL
                // -----------------------------
                var latestPayrollDate = await _context.SalaryStatements.MaxAsync(s => s.Date, cancellationToken);

                var currentPayroll = await _context.SalaryStatements
                    .Where(s => s.Date.Month == latestPayrollDate.Month && s.Date.Year == latestPayrollDate.Year)
                    .ToListAsync(cancellationToken);

                var previousPayroll = await _context.SalaryStatements
                    .Where(s => s.Date.Month == latestPayrollDate.AddMonths(-1).Month && s.Date.Year == latestPayrollDate.AddMonths(-1).Year)
                    .ToListAsync(cancellationToken);

                double totalPayrollUSD = currentPayroll.Sum(s => s.SalaryUSD);
                double totalPayrollLBP = currentPayroll.Sum(s => s.SalaryUSD * 45000); // conversion example
                double prevPayrollUSD = previousPayroll.Sum(s => s.SalaryUSD);
                double momPayrollChange = totalPayrollUSD - prevPayrollUSD;

                // -----------------------------
                // PENDING REQUESTS
                // -----------------------------
                var pendingRequests = await _context.Requests
                    .Where(r => r.HrResponseDate == null)
                    .ToListAsync(cancellationToken);

                int totalPending = pendingRequests.Count;
                int urgentRequests = pendingRequests.Count(r => (r.FromDate - today).TotalDays <= DaysForUrgentRequests);

                // -----------------------------
                // LEAVE BALANCE HEALTH
                // -----------------------------
                var profiles = await _context.Profiles.Where(p => p.IsActive).ToListAsync(cancellationToken);

                double avgLeaveBalance = profiles.Any()
                    ? profiles.Average(p => (double)(p.LeaveBalance + p.SickBalance))
                    : 0;

                int lowBalanceCount = profiles.Count(p => (p.LeaveBalance + p.SickBalance) < (decimal)LowLeaveThreshold);

                string leaveHealth;
                double lowRatio = profiles.Any() ? (double)lowBalanceCount / profiles.Count : 0;
                if (lowRatio < 0.1) leaveHealth = "Healthy";
                else if (lowRatio < 0.3) leaveHealth = "Warning";
                else leaveHealth = "Critical";

                // -----------------------------
                // APPROVAL RATE & PROCESSING TIME
                // -----------------------------
                var requestsProcessed = await _context.Requests
                    .Where(r => r.HrResponseDate.HasValue)
                    .ToListAsync(cancellationToken);

                double approvalRate = requestsProcessed.Any()
                    ? requestsProcessed.Count(r => r.HrStatusId == 1 /* Accepted */) * 100.0 / requestsProcessed.Count
                    : 0;

                double avgProcessingTime = requestsProcessed.Any()
                    ? requestsProcessed.Average(r => (r.HrResponseDate.Value - r.RequestDate).TotalDays)
                    : 0;

                int departmentCount = await _context.Departments.CountAsync(cancellationToken);

                // -----------------------------
                // ALERTS
                // -----------------------------
                var alerts = new List<AlertDto>();
                if (momHeadcountChange < -5) // Example threshold
                    alerts.Add(new AlertDto
                    {
                        Type = "HighTurnover",
                        Message = $"Headcount dropped by {momHeadcountChange} this month",
                        Severity = "High"
                    });
                if (lowRatio > 0.3)
                    alerts.Add(new AlertDto
                    {
                        Type = "LowLeaveBalance",
                        Message = $"{lowBalanceCount} employees have low leave balance",
                        Severity = "Medium"
                    });
                if (avgProcessingTime > 3) // Example SLA
                    alerts.Add(new AlertDto
                    {
                        Type = "DelayedApprovals",
                        Message = $"Average processing time is {avgProcessingTime:F1} days",
                        Severity = "Medium"
                    });

                var report = new ExecutiveDashboardDto
                {
                    TotalHeadcount = totalHeadcount,
                    MonthOverMonthHeadcountChange = momHeadcountChange,
                    TotalPayrollUSD = totalPayrollUSD,
                    TotalPayrollLBP = totalPayrollLBP,
                    MonthOverMonthPayrollChange = momPayrollChange,
                    TotalPendingRequests = totalPending,
                    UrgentRequests = urgentRequests,
                    AverageLeaveBalance = avgLeaveBalance,
                    EmployeesWithLowBalance = lowBalanceCount,
                    LeaveBalanceHealth = leaveHealth,
                    ApprovalRate = approvalRate,
                    AverageProcessingTime = avgProcessingTime,
                    DepartmentCount = departmentCount,
                    Alerts = alerts
                };

                return Result<ExecutiveDashboardDto>.Success(report);
            }
        }
    }
}
