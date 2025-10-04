using Application.Core;
using Application.DTOs;
using Application.Interfaces;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Organization
{
    public class GetOrganization
    {
        public class Query : IRequest<Result<List<ListOrganizationDto>>>
        {
        }

        public class Handler : IRequestHandler<Query, Result<List<ListOrganizationDto>>>
        {
            private readonly DataContext _context;

            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<List<ListOrganizationDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var org = await _context.Profiles
                                        .Select(p => new ListOrganizationDto
                                        {
                                            Id = p.Id,
                                            FirstName = p.FirstName,
                                            LastName = p.LastName,
                                            Email = p.Email,
                                            Position = p.Position,
                                            Department = p.Department != null ? p.Department.Name : string.Empty,
                                            Manager = p.Manager != null ? $"{p.Manager.FirstName} {p.Manager.LastName}" : string.Empty,
                                            ContractStartDate = DateOnly.FromDateTime(p.ContractStartDate),

                                            ProfilePicture = _context.RecordsAttachments
                                                .Where(a => a.RecordId == p.Id && a.AttachmentTypeId == "Profile")
                                                .OrderByDescending(a => a.Id)
                                                .Select(a => a.FileName)
                                                .FirstOrDefault() ?? string.Empty
                                        })
                                        .AsNoTracking()
                                        .ToListAsync(cancellationToken);

                if (org == null)
                    return Result<List<ListOrganizationDto>>.Failure("Couldn't Fetch Organization");

                return Result<List<ListOrganizationDto>>.Success(org);
            }
        }
    }
}
