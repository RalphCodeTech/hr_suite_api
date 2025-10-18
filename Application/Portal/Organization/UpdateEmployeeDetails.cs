using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Portal.Organization
{
    public class UpdateEmployeeDetails
    {
        public class Command : IRequest<Result<string>>
        {
            public int Id { get; set; } // profileId
            public UpdateEmployeeDto Dto { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<string>>
        {
            private readonly DataContext _context;
            private readonly UserManager<AppUser> _userManager;
            private readonly RoleManager<IdentityRole> _roleManager;

            public Handler(DataContext context, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
            {
                _context = context;
                _userManager = userManager;
                _roleManager = roleManager;
            }

            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var profile = await _context.Profiles
                    .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

                    if (profile == null)
                        return Result<string>.Failure("Profile not found.");

                    var appUser = await _userManager.Users
                        .FirstOrDefaultAsync(u => u.Id == profile.AppUserId.ToString(), cancellationToken);

                    if (appUser == null)
                        return Result<string>.Failure("Associated user not found.");

                    profile.FirstName = request.Dto.FirstName;
                    profile.LastName = request.Dto.LastName;
                    profile.Email = request.Dto.Email;
                    profile.MobileNumber = request.Dto.MobileNumber;
                    profile.DateOfBirth = request.Dto.DateOfBirth;
                    profile.ContractStartDate = request.Dto.ContractStartDate.ToDateTime(TimeOnly.MinValue);
                    profile.ManagerId = request.Dto.ManagerId;
                    profile.DepartmentId = request.Dto.DepartmentId;
                    profile.SalaryUSD = request.Dto.Salary;
                    profile.IsHeadOfDepartment = request.Dto.IsHeadOfDepartment;
                    profile.LeaveBalance = (decimal)request.Dto.AnnualLeaveBalance;
                    profile.SickBalance = (decimal)request.Dto.SickLeaveBalance;

                    appUser.FirstName = request.Dto.FirstName;
                    appUser.LastName = request.Dto.LastName;
                    appUser.Email = request.Dto.Email;
                    appUser.UserName = request.Dto.Email;
                    appUser.NormalizedEmail = request.Dto.Email.ToUpperInvariant();
                    appUser.NormalizedUserName = request.Dto.Email.ToUpperInvariant();

                    var currentRoles = await _userManager.GetRolesAsync(appUser);
                    var newRole = request.Dto.Role;

                    if (!string.IsNullOrWhiteSpace(newRole) && !currentRoles.Contains(newRole))
                    {
                        await _userManager.RemoveFromRolesAsync(appUser, currentRoles);

                        if (!await _roleManager.RoleExistsAsync(newRole))
                            await _roleManager.CreateAsync(new IdentityRole(newRole));

                        await _userManager.AddToRoleAsync(appUser, newRole);
                    }

                    await _context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return Result<string>.Success("Employee updated successfully.");
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Result<string>.Failure("Couldn't update employee details.");
                }

            }
        }


    }
}
