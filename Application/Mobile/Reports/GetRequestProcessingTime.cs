using Application.Core;
using Application.DTOs.Reports;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Reports
{
    public class GetRequestProcessingTime
    {
        public class Query : IRequest<Result<RequestProcessingTimeReportDto>>
        {
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<RequestProcessingTimeReportDto>>
        {
            private readonly DataContext _context;
            public Handler(DataContext context) => _context = context;

            public async Task<Result<RequestProcessingTimeReportDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var requestsQuery = _context.Requests
                    .Include(r => r.Profile)
                    .ThenInclude(p => p.Manager)
                    .Include(r => r.RequestType)
                    .AsQueryable();

                if (request.StartDate.HasValue)
                    requestsQuery = requestsQuery.Where(r => r.RequestDate >= request.StartDate.Value);
                if (request.EndDate.HasValue)
                    requestsQuery = requestsQuery.Where(r => r.RequestDate <= request.EndDate.Value);

                var requests = await requestsQuery.ToListAsync(cancellationToken);

                if (!requests.Any())
                {
                    return Result<RequestProcessingTimeReportDto>.Success(new RequestProcessingTimeReportDto
                    {
                        AverageProcessingTimeDays = 0,
                        AverageManagerApprovalTime = 0,
                        AverageHRApprovalTime = 0,
                        ByRequestType = new List<ProcessingTimeByTypeDto>(),
                        ByManager = new List<ProcessingTimeByManagerDto>(),
                        RequestsExceedingSLA = 0
                    });
                }

                // Overall average processing time: RequestDate to final decision (HR or Manager)
                var overallProcessingTimes = requests
                    .Select(r =>
                    {
                        var endDate = r.HrResponseDate ?? r.ManagerResponseDate;
                        return endDate.HasValue ? (endDate.Value - r.RequestDate).TotalDays : (double?)null;
                    })
                    .Where(x => x.HasValue)
                    .Select(x => x.Value);

                double avgProcessingTime = overallProcessingTimes.Any() ? overallProcessingTimes.Average() : 0;

                // Manager approval time: skip if null, or use HR if HR acts as manager
                var managerTimes = requests
                    .Select(r =>
                    {
                        // HR acting as manager
                        bool hrIsManager = r.Profile.ManagerId == r.Profile.Id;
                        if (hrIsManager)
                            return (double?)null;

                        return r.ManagerResponseDate.HasValue ? (r.ManagerResponseDate.Value - r.RequestDate).TotalDays : (double?)null;
                    })
                    .Where(x => x.HasValue)
                    .Select(x => x.Value);

                double avgManagerTime = managerTimes.Any() ? managerTimes.Average() : 0;

                // HR approval time
                var hrTimes = requests
                    .Select(r =>
                    {
                        // Use HR response if exists, otherwise null
                        return r.HrResponseDate.HasValue ? (r.HrResponseDate.Value - r.RequestDate).TotalDays : (double?)null;
                    })
                    .Where(x => x.HasValue)
                    .Select(x => x.Value);

                double avgHRTime = hrTimes.Any() ? hrTimes.Average() : 0;

                // By request type
                var byRequestType = requests
                    .GroupBy(r => r.RequestType.Name)
                    .Select(g => new ProcessingTimeByTypeDto
                    {
                        RequestType = g.Key,
                        AverageProcessingTime = g
                            .Select(r =>
                            {
                                var end = r.HrResponseDate ?? r.ManagerResponseDate;
                                return end.HasValue ? (end.Value - r.RequestDate).TotalDays : 0;
                            })
                            .DefaultIfEmpty(0)
                            .Average()
                    })
                    .ToList();

                // By manager
                var byManager = requests
                    .Where(r => r.Profile.ManagerId.HasValue && r.Profile.ManagerId != r.Profile.Id && r.ManagerResponseDate.HasValue) // exclude HR acting as manager
                    .GroupBy(r => r.Profile.Manager)
                    .Select(g => new ProcessingTimeByManagerDto
                    {
                        ManagerName = g.Key != null ? $"{g.Key.FirstName} {g.Key.LastName}" : "Unknown",
                        AverageApprovalTime = g
                            .Select(r => (r.ManagerResponseDate.HasValue ? (r.ManagerResponseDate.Value - r.RequestDate).TotalDays : 0))
                            .DefaultIfEmpty(0)
                            .Average(),
                        RequestsProcessed = g.Count()
                    })
                    .ToList();

                // Requests exceeding SLA (>3 days from RequestDate to HR response if exists)
                int requestsExceedingSLA = requests
                    .Count(r => r.HrResponseDate.HasValue && (r.HrResponseDate.Value - r.RequestDate).TotalDays > 3);

                var report = new RequestProcessingTimeReportDto
                {
                    AverageProcessingTimeDays = avgProcessingTime,
                    AverageManagerApprovalTime = avgManagerTime,
                    AverageHRApprovalTime = avgHRTime,
                    ByRequestType = byRequestType,
                    ByManager = byManager,
                    RequestsExceedingSLA = requestsExceedingSLA
                };

                return Result<RequestProcessingTimeReportDto>.Success(report);
            }
        }
    }
}
