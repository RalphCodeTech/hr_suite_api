using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;
using static Utilities.SD;

namespace Application.Mobile.Reports
{
    public class GetPendingLeaveRequests
    {
        public class Query : IRequest<Result<PendingLeaveRequestsReportDto>> { }

        public class Handler : IRequestHandler<Query, Result<PendingLeaveRequestsReportDto>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<Result<PendingLeaveRequestsReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var today = DateTime.UtcNow.Date;

                var pendingRequestsQuery = _context.Requests
                    .Include(r => r.Profile)
                        .ThenInclude(e => e.Department)
                    .Where(r => r.ManagerStatusId == (int)SD.RequestStatus.Pending
                             || r.HrStatusId == (int)SD.RequestStatus.Pending);

                var requestsList = await pendingRequestsQuery
                    .Select(r => new PendingRequestDetailDto
                    {
                        Id = r.Id,
                        EmployeeName = r.Profile.FirstName + " " + r.Profile.LastName,
                        RequestType = r.RequestType.Name,
                        FromDate = r.FromDate,
                        ToDate = r.ToDate,
                        TotalDays = EF.Functions.DateDiffDay(r.FromDate, r.ToDate) + 1,
                        Status = r.ManagerStatusId == (int)SD.RequestStatus.Pending ? "PendingManager" :
                                 r.HrStatusId == (int)SD.RequestStatus.Pending ? "PendingHR" : "Other",
                        DaysPending = EF.Functions.DateDiffDay(r.CreatedDate, today),
                        IsUrgent = EF.Functions.DateDiffDay(today, r.FromDate) <= 7,
                        Department = r.Profile.Department.Name
                    })
                    .ToListAsync(cancellationToken);

                var report = new PendingLeaveRequestsReportDto
                {
                    TotalPending = requestsList.Count,
                    PendingManager = requestsList.Count(r => r.Status == "PendingManager"),
                    PendingHR = requestsList.Count(r => r.Status == "PendingHR"),
                    UrgentRequests = requestsList.Count(r => r.IsUrgent),
                    Requests = requestsList
                };

                return Result<PendingLeaveRequestsReportDto>.Success(report);
            }
        }
    }
}
