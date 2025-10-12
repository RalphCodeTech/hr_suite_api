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
    public class GetManagers
    {
        public class Query : IRequest<Result<List<OptionDto>>>
        {
        }


        public class Handler : IRequestHandler<Query, Result<List<OptionDto>>>
        {
            private readonly DataContext _context;

            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<List<OptionDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var managers = await _context.Profiles
                .Where(m => _context.Profiles.Select(p => p.ManagerId).Contains(m.Id))
                .Select(m => new OptionDto
                {
                    Id = m.Id,
                    Name = $"{m.FirstName} {m.LastName}",
                })
                .ToListAsync(cancellationToken);

                if (managers == null)
                    return Result<List<OptionDto>>.Failure("User not found");

                return Result<List<OptionDto>>.Success(managers);
            }
        }

    }
}
