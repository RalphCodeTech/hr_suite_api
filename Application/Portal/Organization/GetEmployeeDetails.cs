using Application.Core;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;

namespace Application.Portal.Organization
{
    public class GetEmployeeDetails
    {
        public class Query : IRequest<Result<EmployeeDetailsDto>>
        {
            public int Id { get; set; }
            public string UserRole { get; set; }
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
                        Position = p.Position ?? string.Empty,
                        Department = p.Department.Name,
                        Manager = p.Manager != null ? $"{p.Manager.FirstName} {p.Manager.LastName}" : string.Empty,
                        ContractStartDate = p.ContractStartDate,
                        ProfilePicture = _context.RecordsAttachments
                            .Where(a => a.RecordId == p.Id && a.AttachmentTypeId == "Profile")
                            .OrderByDescending(a => a.Id)
                            .Select(a => a.FileName)
                            .FirstOrDefault() ?? string.Empty,

                        Role = (
                                from ur in _context.UserRoles
                                join r in _context.Roles on ur.RoleId equals r.Id
                                where ur.UserId == p.AppUserId
                                select r.Name
                            ).FirstOrDefault() ?? string.Empty,

                        // Only fill sensitive fields if requester is admin
                        MobileNumber = request.UserRole == SD.Role_Admin || request.UserRole == SD.Role_CEO ? p.MobileNumber : null,
                        DateOfBirth = request.UserRole == SD.Role_Admin || request.UserRole == SD.Role_CEO ? p.DateOfBirth.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
                        Salary = (int?)(request.UserRole == SD.Role_Admin || request.UserRole == SD.Role_CEO ? p.SalaryUSD : default),
                        AnnualLeaveBalance = request.UserRole == SD.Role_Admin || request.UserRole == SD.Role_CEO ? p.LeaveBalance : default,
                        SickLeaveBalance = request.UserRole == SD.Role_Admin || request.UserRole == SD.Role_CEO ? p.SickBalance : default
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (profile == null)
                    return Result<EmployeeDetailsDto>.Failure("User not found");

                return Result<EmployeeDetailsDto>.Success(profile);
            }
        }
    }
}
