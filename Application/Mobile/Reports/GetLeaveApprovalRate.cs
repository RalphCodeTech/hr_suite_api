using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using static Utilities.SD;

namespace Application.Mobile.Reports
{
    public class GetLeaveApprovalRate
    {
        public class Query : IRequest<Result<LeaveApprovalRateReportDto>>
        {
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<LeaveApprovalRateReportDto>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<Result<LeaveApprovalRateReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var leaveRequestsQuery = _context.Requests.AsQueryable();

                if (request.StartDate.HasValue)
                    leaveRequestsQuery = leaveRequestsQuery.Where(r => r.CreatedDate >= request.StartDate.Value);

                if (request.EndDate.HasValue)
                    leaveRequestsQuery = leaveRequestsQuery.Where(r => r.CreatedDate <= request.EndDate.Value);

                var allRequests = await leaveRequestsQuery.ToListAsync(cancellationToken);

                var totalRequests = allRequests.Count;
                var approvedRequests = allRequests.Count(r => r.ManagerStatusId == (int)RequestStatus.Accepted
                                                            && r.HrStatusId == (int)RequestStatus.Accepted);
                var rejectedRequests = allRequests.Count(r => r.ManagerStatusId == (int)RequestStatus.Rejected
                                                            || r.HrStatusId == (int)RequestStatus.Rejected);

                double approvalRate = totalRequests == 0 ? 0 : approvedRequests * 100.0 / totalRequests;
                double rejectionRate = totalRequests == 0 ? 0 : rejectedRequests * 100.0 / totalRequests;

                double avgProcessingTime = totalRequests == 0
                    ? 0
                    : allRequests.Average(r => ((r.HrResponseDate ?? DateTime.UtcNow) - r.CreatedDate).TotalDays);

                // By request type
                var byType = allRequests
                                .GroupBy(r => r.RequestType?.Name ?? "Unknown")
                                .Select(g => new ApprovalRateByTypeDto
                                {
                                    RequestType = g.Key,
                                    TotalRequests = g.Count(),
                                    ApprovalRate = g.Count() == 0 ? 0 :
                                        g.Count(r => r.ManagerStatusId == (int)RequestStatus.Accepted
                                                  && r.HrStatusId == (int)RequestStatus.Accepted) * 100.0 / g.Count()
                                })
                                .ToList();

                // Rejection reasons
                var rejectionReasons = allRequests
                    .Where(r => r.ManagerStatusId == (int)RequestStatus.Rejected || r.HrStatusId == (int)RequestStatus.Rejected)
                    .GroupBy(r => new { r.ManagerNotes, r.HrNotes })
                    .Select(g => new RejectionReasonDto
                    {
                        Reason = $"{(string.IsNullOrEmpty(g.Key.ManagerNotes) ? "" : $"Manager: {g.Key.ManagerNotes}")}{(!string.IsNullOrEmpty(g.Key.ManagerNotes) && !string.IsNullOrEmpty(g.Key.HrNotes) ? " | " : "")}{(string.IsNullOrEmpty(g.Key.HrNotes) ? "" : $"HR: {g.Key.HrNotes}")}".Trim(),
                        Count = g.Count()
                    })
                    .Where(r => !string.IsNullOrEmpty(r.Reason))
                    .ToList();

                // Add unknown reason if there are any empty ones
                var unknownCount = allRequests
                    .Count(r => (r.ManagerStatusId == (int)RequestStatus.Rejected || r.HrStatusId == (int)RequestStatus.Rejected)
                            && string.IsNullOrEmpty(r.ManagerNotes) && string.IsNullOrEmpty(r.HrNotes));

                if (unknownCount > 0)
                {
                    rejectionReasons.Add(new RejectionReasonDto { Reason = "Unknown", Count = unknownCount });
                }

                var report = new LeaveApprovalRateReportDto
                {
                    TotalRequests = totalRequests,
                    ApprovedRequests = approvedRequests,
                    RejectedRequests = rejectedRequests,
                    ApprovalRate = approvalRate,
                    RejectionRate = rejectionRate,
                    AverageProcessingTimeDays = avgProcessingTime,
                    ByRequestType = byType,
                    RejectionReasons = rejectionReasons
                };

                return Result<LeaveApprovalRateReportDto>.Success(report);
            }
        }
    }

}
