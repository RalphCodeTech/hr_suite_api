using Application.Abstraction;
using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;

namespace Application.Mobile.Accounts
{
    public class ResetPassword
    {
        public class Command : IRequest<Result<string>>
        {
            public ResetPasswordDto RequestDto;
        }


        public class Handler : IRequestHandler<Command, Result<string>>
        {
            private readonly DataContext _context;
            private readonly IMailService _emailService;
            private readonly UserManager<AppUser> _userManager;

            public Handler(DataContext context, UserManager<AppUser> userManager, IMailService mailService)
            {
                _context = context;
                _userManager = userManager;
                _emailService = mailService;
            }

            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                var user = await _userManager.FindByEmailAsync(request.RequestDto.Email);
                if (user == null)
                    return Result<string>.Failure("User Not Found");

                if (string.IsNullOrWhiteSpace(request.RequestDto.Otp))
                {
                    var otp = new Random().Next(100000, 999999).ToString();

                    user.PasswordResetOtp = otp;
                    user.PasswordResetOtpExpiry = DateTime.UtcNow.AddMinutes(5);
                    await _userManager.UpdateAsync(user);
                    if (user != null)
                    {
                        var mailMessage = new MailMessage
                        {
                            To = [new MailBox { Name = user.UserName, Mail = user.Email }],
                            Subject = "Password Reset OTP",
                            Body = $"<p>Your password reset code is: <strong>{otp}</strong></p><p>It expires in 10 minutes.</p>"
                        };

                        await _emailService.SendEmailAsync(mailMessage);

                        return Result<string>.Success("OTP sent to your email.");
                    }
                    else
                    {
                        return Result<string>.Failure("User Not Found");
                    }
                }

                if (user.PasswordResetOtp != request.RequestDto.Otp ||
                    user.PasswordResetOtpExpiry == null ||
                    user.PasswordResetOtpExpiry < DateTime.UtcNow)
                {
                    return Result<string>.Failure("Wrong OTP or it has been expired.");
                }

                if (string.IsNullOrWhiteSpace(request.RequestDto.NewPassword))
                    return Result<string>.Failure("Password is empty.");

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, request.RequestDto.NewPassword);

                if (!result.Succeeded)
                    return Result<string>.Failure("Something went wrong while updating your password.");

                user.PasswordResetOtp = null;
                user.PasswordResetOtpExpiry = null;
                await _userManager.UpdateAsync(user);

                return Result<string>.Success("Password reset successfully.");
            }


        }
    }
}
