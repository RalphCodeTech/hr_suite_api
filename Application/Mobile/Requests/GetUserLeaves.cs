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
    public class GetUserLeaves
    {
        public class Query : IRequest<Result<List<RequestsDto>>>
        {
            public int Id { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<List<RequestsDto>>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<List<RequestsDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var requests = await _context.Requests.Where(x => x.Profile.Id == request.Id && x.FromDate >= DateTime.Today)
                                                            .OrderBy(x => x.FromDate)
                                                            .Select(x => new RequestsDto
                                                            {
                                                                FromDate = x.FromDate,
                                                                ToDate = x.ToDate,
                                                                IsFromHalfDay = x.IsFromHalfDay,
                                                                IstoHalfDay = x.IsToHalfDay
                                                            }).ToListAsync(cancellationToken: cancellationToken);

                if (requests == null)
                {
                    return Result<List<RequestsDto>>.Failure("Couldn't fetch your requests.");
                }
                return Result<List<RequestsDto>>.Success(requests);

            }

        }
    }
}
