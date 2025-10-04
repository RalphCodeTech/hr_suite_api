using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using static Utilities.SD;

namespace Application.Mobile.Reports
{
    public class GetPendingRequestsDashboard
    {
        public class Query : IRequest<Result<PendingRequestsDashboardDto>> { }

        public class Handler : IRequestHandler<Query, Result<PendingRequestsDashboardDto>>
        {
            private readonly DataContext _context;
            public Handler(DataContext context) => _context = context;

            public async Task<Result<PendingRequestsDashboardDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var today = DateTime.UtcNow;

                var pendingRequestsQuery = _context.Requests
                    .Include(r => r.Profile)
                    .ThenInclude(p => p.Manager)
                    .Include(r => r.RequestType)
                    .AsQueryable();

                // Only pending requests (manager or HR)
                var pendingRequests = await pendingRequestsQuery
                    .Where(r => r.ManagerStatusId == (int)RequestStatus.Pending || r.HrStatusId == (int)RequestStatus.Pending)
                    .ToListAsync(cancellationToken);

                int totalPending = pendingRequests.Count;
                int pendingManager = pendingRequests.Count(r => r.ManagerStatusId == (int)RequestStatus.Pending);
                int pendingHR = pendingRequests.Count(r => r.HrStatusId == (int)RequestStatus.Pending);

                // Aging buckets
                var agingBuckets = new List<AgingBucketDto>
                {
                    new AgingBucketDto
                    {
                        Bucket = "0-3 days",
                        Count = pendingRequests.Count(r => (today - r.RequestDate).TotalDays <= 3)
                    },
                    new AgingBucketDto
                    {
                        Bucket = "3-7 days",
                        Count = pendingRequests.Count(r => (today - r.RequestDate).TotalDays > 3 && (today - r.RequestDate).TotalDays <= 7)
                    },
                    new AgingBucketDto
                    {
                        Bucket = ">7 days",
                        Count = pendingRequests.Count(r => (today - r.RequestDate).TotalDays > 7)
                    }
                };

                // Urgent requests: start within 7 days
                var urgentRequests = pendingRequests
                    .Where(r => (r.FromDate - today).TotalDays <= 7)
                    .Select(r => new PendingRequestDetailDto
                    {
                        Id = r.Id,
                        EmployeeName = $"{r.Profile.FirstName} {r.Profile.LastName}",
                        RequestType = r.RequestType.Name,
                        FromDate = r.FromDate,
                        ToDate = r.ToDate,
                        TotalDays = (double)r.TotalDays,
                        Status = r.ManagerStatusId == (int)RequestStatus.Pending ? "PendingManager" : "PendingHR",
                        DaysPending = (int)(today - r.RequestDate).TotalDays,
                        IsUrgent = (r.FromDate - today).TotalDays <= 7,
                        Department = r.Profile.Department?.Name ?? "Unknown"
                    })
                    .ToList();

                var dashboard = new PendingRequestsDashboardDto
                {
                    TotalPending = totalPending,
                    PendingManager = pendingManager,
                    PendingHR = pendingHR,
                    AgingBuckets = agingBuckets,
                    UrgentRequests = urgentRequests
                };

                return Result<PendingRequestsDashboardDto>.Success(dashboard);
            }
        }
    }
}
