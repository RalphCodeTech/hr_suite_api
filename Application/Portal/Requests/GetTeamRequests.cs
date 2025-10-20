using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;

namespace Application.Portal.Requests
{
    public class GetTeamRequests
    {
        public class Query : IRequest<Result<List<TeamRequestsDto>>>
        {
            public string Id { get; set; }
            public string Role { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<List<TeamRequestsDto>>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<List<TeamRequestsDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var managerProfileId = await _context.Profiles
                    .Where(p => p.AppUserId == request.Id)
                    .Select(p => p.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                bool isAdmin = request.Role == SD.Role_Admin;

                var query = _context.Requests
                    .Include(x => x.RequestType)
                    .Include(x => x.Profile)
                    .Where(x =>
                        (x.Profile.ManagerId == managerProfileId &&
                         x.ManagerStatusId == (int)SD.RequestStatus.Pending)

                        || (isAdmin &&
                            (x.ManagerStatusId == (int)SD.RequestStatus.Accepted || x.ManagerStatusId == (int)SD.RequestStatus.NoDecision) &&
                            x.HrStatusId == (int)SD.RequestStatus.Pending)
                    );

                var requests = await query
                    .OrderByDescending(x => x.FromDate)
                    .Select(x => new TeamRequestsDto
                    {
                        Id = x.Id,
                        Requestor = $"{x.Profile.FirstName} {x.Profile.LastName}",
                        RequestName = x.RequestType.Name,
                        FromDate = x.FromDate,
                        ToDate = x.ToDate,
                        IsFromAM = x.IsFromAM,
                        IsToAM = x.IsToAM,
                        ManagerStatus = x.ManagerStatus.Name,
                        HrStatus = x.HrStatus.Name,
                        TotalDays = x.TotalDays,
                        CreatedDate = x.CreatedDate
                    })
                    .ToListAsync(cancellationToken);




                if (requests == null)
                {
                    return Result<List<TeamRequestsDto>>.Failure("Couldn't fetch the requests.");
                }
                return Result<List<TeamRequestsDto>>.Success(requests);

            }

        }
    }
}
