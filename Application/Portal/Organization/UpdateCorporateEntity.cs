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
    public class UpdateCorporateEntity
    {
        public class Command : IRequest<Result<string>>
        {
            public CorporateEntityDto dto { get; set; }
        }


        public class Handler : IRequestHandler<Command, Result<string>>
        {
            private readonly DataContext _context;

            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                var corporateEntity = await _context.CorporateEntities.FirstOrDefaultAsync(cancellationToken: cancellationToken);

                if (corporateEntity == null)
                    return Result<string>.Failure("Corporate Entity not found");

                corporateEntity.Name = request.dto.Name;
                corporateEntity.WfhPerWeek = request.dto.WfhPerWeek;
                corporateEntity.ExchangeRate = request.dto.ExchangeRate;

                _context.CorporateEntities.Update(corporateEntity);
                await _context.SaveChangesAsync(cancellationToken);

                return Result<string>.Success("Corporate Entity updated successfully.");
            }
        }

    }
}
