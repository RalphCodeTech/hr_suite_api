using Application.Core;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;
using static Application.DTOs.BaseRequestDto;
using static Utilities.SD;

namespace Application.Mobile.Requests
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
                var requests = await _context.Requests
                                            .Where(x =>
                                                x.Profile.ManagerId == _context.Profiles
                                                    .Where(p => p.AppUserId == request.Id)
                                                    .Select(p => p.Id)
                                                    .FirstOrDefault()
                                                || (request.Role == SD.Role_Admin
                                                    && x.ManagerStatusId == (int)SD.RequestStatus.Accepted
                                                    && x.HrStatusId == (int)SD.RequestStatus.Pending))
                                            .Include(x => x.RequestType)
                                            .Include(x => x.Profile)
                                            .OrderByDescending(x => x.FromDate)
                                            .Select(x => new TeamRequestsDto
                                            {
                                                Id = x.Id,
                                                Requestor = $"{x.Profile.FirstName} {x.Profile.LastName}",
                                                RequestName = x.RequestType.Name,
                                                FromDate = x.FromDate,
                                                ToDate = x.ToDate,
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
