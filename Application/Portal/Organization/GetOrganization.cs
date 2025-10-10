using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace Application.Portal.Organization
{
    public class GetOrganization
    {
        public class Query : IRequest<Result<PagedList<ListOrganizationDto>>>
        {
            public PagingParams Params { get; set; }
            public string? Keyword { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<PagedList<ListOrganizationDto>>>
        {
            private readonly DataContext _context;

            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<PagedList<ListOrganizationDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var orgQuery = _context.Profiles
                                        .Include(p => p.Department)
                                        .AsNoTracking();

                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    orgQuery = ApplyFilter(orgQuery, request);
                }

                var count = await orgQuery.CountAsync(cancellationToken);

                var items = await orgQuery
                    .Skip((request.Params.PageNumber - 1) * request.Params.PageSize)
                    .Take(request.Params.PageSize)
                    .ToListAsync(cancellationToken);

                if (items == null)
                    return Result<PagedList<ListOrganizationDto>>.Failure("Couldn't Fetch Organization");

                var org = items.Select(p => new ListOrganizationDto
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
                                });

                var pagedResult = new PagedList<ListOrganizationDto>(org, count, request.Params.PageNumber, request.Params.PageSize);

                return Result<PagedList<ListOrganizationDto>>.Success(pagedResult);
            }

            private IQueryable<Profile> ApplyFilter(IQueryable<Profile> profiles, Query request)
            {

                return profiles.Where(x => x.FirstName.Contains(request.Keyword)
                                        || x.LastName.Contains(request.Keyword)
                                        || x.Email.Contains(request.Keyword)
                                        || x.MobileNumber.Contains(request.Keyword)
                                        || x.Position.Contains(request.Keyword)
                                        || x.Email.Contains(request.Keyword)
                                        || x.Department.Name.Contains(request.Keyword));
            }

        }
    }
}