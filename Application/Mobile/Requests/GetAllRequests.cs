using Application.Core;
using Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;

namespace Application.Mobile.Requests
{
    public class GetAllRequests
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
                bool canView = request.Role == SD.Role_Admin || request.Role == SD.Role_CEO;

                if (!canView)
                {
                    return Result<List<TeamRequestsDto>>.Failure("You cannot view this list");
                }

                var query = _context.Requests
                .Include(x => x.RequestType)
                .Include(x => x.Profile)
                .Where(x => x.FromDate > DateTime.UtcNow);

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
