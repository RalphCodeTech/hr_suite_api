using Application.Core;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;
using static Application.DTOs.BaseRequestDto;
using static Utilities.SD;

namespace Application.Portal.Requests
{
    public class GetMyRequests
    {
        public class Query : IRequest<Result<List<MyRequestsDto>>>
        {
            public string Id { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<List<MyRequestsDto>>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<List<MyRequestsDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var requests = await _context.Requests.Where(x => x.Profile.AppUserId == request.Id)
                                                            .Include(x => x.RequestType)
                                                            .Include(x => x.Profile)
                                                            .OrderByDescending(x => x.CreatedDate)
                                                            .Select(x => new MyRequestsDto
                                                            {
                                                                Id = x.Id,
                                                                Manager = $"{x.Profile.Manager.FirstName} {x.Profile.Manager.LastName}" ?? string.Empty,
                                                                RequestName = x.RequestType.Name,
                                                                FromDate = x.FromDate,
                                                                ToDate = x.ToDate,
                                                                IsFromAM = x.IsFromAM,
                                                                IsToAM = x.IsToAM,
                                                                ManagerStatus = x.ManagerStatus.Name,
                                                                HrStatus = x.HrStatus.Name,
                                                                TotalDays = x.TotalDays,
                                                                CreatedDate = x.CreatedDate
                                                            }).ToListAsync(cancellationToken: cancellationToken);

                if(requests == null)
                {
                    return Result<List<MyRequestsDto>>.Failure("Couldn't fetch your requests.");
                }
                return Result<List<MyRequestsDto>>.Success(requests);

            }

        }
    }
}
