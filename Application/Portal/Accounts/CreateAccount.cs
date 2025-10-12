using Application.Core;
using Application.DTOs;
using Application.Interfaces;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Persistence;
using System;
using Utilities;

namespace Application.Portal.Accounts
{
    public class CreateAccount
    {
        public class Command : IRequest<Result<string>>
        {
            public RegisterDto NewUser { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<string>>
        {
            private readonly DataContext _context;
            private readonly UserManager<AppUser> _userManager;
            public Handler(DataContext dataContext, UserManager<AppUser> userManager)
            {
                _context = dataContext;
                _userManager = userManager;
            }

            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    AppUser user = new()
                    {
                        FirstName = request.NewUser.FirstName,
                        LastName = request.NewUser.LastName,
                        Email = request.NewUser.Email,
                        UserName = request.NewUser.Email.Split('@').First(),
                    };

                    var result = await _userManager.CreateAsync(user, request.NewUser.Password);

                    if (!result.Succeeded)
                    {
                        return Result<string>.Failure("Failed to create account!");
                    }

                    string role = SD.Roles.FirstOrDefault(r =>
                                             string.Equals(r, request.NewUser.Role, StringComparison.OrdinalIgnoreCase))!;


                    _userManager.AddToRoleAsync(user, role).GetAwaiter().GetResult();

                    Profile profile = new()
                    {
                        AppUserId = user.Id,
                        FirstName = request.NewUser.FirstName,
                        LastName = request.NewUser.LastName,
                        Email = request.NewUser.Email,
                        ContractStartDate = request.NewUser.ContractStartDate.ToDateTime(TimeOnly.MinValue),
                        Position = request.NewUser.Position,
                        DepartmentId = request.NewUser.DepartmentId,
                        ManagerId = request.NewUser.ManagerId == 0 ? null : request.NewUser.ManagerId,
                        LeaveBalance = request.NewUser.LeaveBalance,
                        SickBalance = request.NewUser.SickBalance,
                        UserName = user.UserName,
                        MobileNumber = request.NewUser.MobileNumber,
                        CreateDate = DateTime.UtcNow,
                        IsHeadOfDepartment = request.NewUser.Role != SD.Role_Member && request.NewUser.IsHeadOfDepartment,
                        SalaryUSD = request.NewUser.Salary,
                        AllowedLeave = (double)request.NewUser.LeaveBalance / 12,
                        IsActive = true
                    };

                    _context.Profiles.Add(profile);
                    await _context.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    return Result<string>.Success("Account created successfully!");
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Result<string>.Failure("Couldn't Create Account!");
                }
            }



        }
    }
}
