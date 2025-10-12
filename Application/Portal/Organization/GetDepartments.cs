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
    public class GetDepartments
    {
        public class Query : IRequest<Result<List<OptionDto>>>
        {
            public string Id { get; set; }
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
                var departments = await _context.Departments.Select(d => new OptionDto
                {
                    Id = d.Id,
                    Name = d.Name
                }).ToListAsync(cancellationToken: cancellationToken);

                if (departments == null)
                    return Result<List<OptionDto>>.Failure("User not found");

                return Result<List<OptionDto>>.Success(departments);
            }
        }

    }
}
