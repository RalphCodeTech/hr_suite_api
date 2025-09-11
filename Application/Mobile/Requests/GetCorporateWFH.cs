using Application.Core;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Requests
{
    public class GetCorporateWFH
    {
        public class Query : IRequest<Result<int>>
        {
            public int Id { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<int>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<int>> Handle(Query request, CancellationToken cancellationToken)
            {
                int CorporateWfh = await _context.CorporateEntities.Where(x => x.Id == 1)
                                            .Select(x => x.WfhPerWeek).FirstOrDefaultAsync();

                if (CorporateWfh == 0)
                {
                    return Result<int>.Failure("Couldn't fetch your requests.");
                }
                return Result<int>.Success(CorporateWfh);

            }

        }
    }
}
