using Application.Core;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Portal.Organization
{
    public class GetEmployeeDetails
    {
        public class Query : IRequest<Result<EmployeeDetailsDto>>
        {
            public int Id { get; set; }
        }


        public class Handler : IRequestHandler<Query, Result<EmployeeDetailsDto>>
        {
            private readonly DataContext _context;

            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<EmployeeDetailsDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var profile = await _context.Profiles
                    .Where(p => p.Id == request.Id)
                    .Select(p => new EmployeeDetailsDto
                    {
                        FirstName = p.FirstName,
                        LastName = p.LastName,
                        Email = p.Email,
                        Position = p.Position,
                        Department = p.Department.Name,
                        Manager = p.Manager.FirstName == null ? string.Empty : $"{p.Manager.FirstName} {p.Manager.LastName}",
                        ContractStartDate = p.ContractStartDate,
                        ProfilePicture = _context.RecordsAttachments
                                                .Where(a => a.RecordId == p.Id && a.AttachmentTypeId == "Profile")
                                                .OrderByDescending(a => a.Id)
                                                .Select(a => a.FileName)
                                                .FirstOrDefault() ?? string.Empty


                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (profile == null)
                    return Result<EmployeeDetailsDto>.Failure("User not found");

                return Result<EmployeeDetailsDto>.Success(profile);
            }
        }
    }
}
