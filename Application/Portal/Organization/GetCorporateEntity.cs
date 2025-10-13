using Application.Core;
using Application.DTOs;
using Application.Interfaces;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Portal.Organization
{
    public class GetCorporateEntity
    {
        public class Query : IRequest<Result<CorporateEntityDto>>
        {
        }


        public class Handler : IRequestHandler<Query, Result<CorporateEntityDto>>
        {
            private readonly DataContext _context;

            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<CorporateEntityDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var corporateEntity = await _context.CorporateEntities.Select(ce => new CorporateEntityDto
                {
                    Name = ce.Name,
                    WfhPerWeek = ce.WfhPerWeek,
                    ExchangeRate = (int)ce.ExchangeRate
                }).FirstOrDefaultAsync(cancellationToken: cancellationToken);

                if (corporateEntity == null)
                    return Result<CorporateEntityDto>.Failure("Corporate Entity not found");

                return Result<CorporateEntityDto>.Success(corporateEntity);
            }
        }

    }
}
