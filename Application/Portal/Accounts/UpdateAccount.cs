using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Portal.Accounts
{
    public class UpdateAccount
    {
        public class Command : IRequest<Result<Unit>>
        {
            public string UserId { get; set; }
            public UpdateAccountDto UpdateDto { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<Unit>>
        {
            private readonly DataContext _context;
            private readonly UserManager<AppUser> _userManager;

            public Handler(DataContext context, UserManager<AppUser> userManager)
            {
                _context = context;
                _userManager = userManager;
            }

            public async Task<Result<Unit>> Handle(Command request, CancellationToken cancellationToken)
            {
                var profile = await _context.Profiles
                    .FirstOrDefaultAsync(p => p.AppUserId == request.UserId, cancellationToken);

                if (profile == null)
                    return Result<Unit>.Failure("User not found");

                // Update mobile number if provided
                if (!string.IsNullOrWhiteSpace(request.UpdateDto.MobileNumber))
                {
                    profile.MobileNumber = request.UpdateDto.MobileNumber;
                }

                // Update password if provided
                if (!string.IsNullOrWhiteSpace(request.UpdateDto.Password))
                {
                    var user = await _userManager.FindByIdAsync(request.UserId);
                    if (user == null)
                        return Result<Unit>.Failure("User not found");

                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var result = await _userManager.ResetPasswordAsync(user, token, request.UpdateDto.Password);

                    if (!result.Succeeded)
                        return Result<Unit>.Failure("Failed to update password");
                }

                var saveResult = await _context.SaveChangesAsync(cancellationToken) > 0;

                if (!saveResult)
                    return Result<Unit>.Failure("Failed to update account");

                return Result<Unit>.Success(Unit.Value, "Account updated successfully");
            }
        }
    }
}
