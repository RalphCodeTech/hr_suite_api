using Application.Core;
using Application.DTOs;
using Application.Abstraction;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Persistence;
using Serilog;
using System.Net.Mail;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Portal.Accounts
{
    public class SignIn
    {
        public class Command : IRequest<Result<AdminUserDto>>
        {
            public SignInDto SignInDto { get; set; }
        }


        public class Handler : IRequestHandler<Command, Result<AdminUserDto>>
        {
            private readonly DataContext _context;
            private readonly UserManager<AppUser> _userManager;
            private readonly ITokenService _tokenService;
            public Handler(DataContext dataContext, UserManager<AppUser> userManager, ITokenService tokenService)
            {
                _context = dataContext;
                _userManager = userManager;
                _tokenService = tokenService;
            }

            public async Task<Result<AdminUserDto>> Handle(Command request, CancellationToken cancellationToken)
            {
                var account = await (from u in _context.Users
                                     join ur in _context.UserRoles on u.Id equals ur.UserId
                                     join r in _context.Roles on ur.RoleId equals r.Id
                                     join p in _context.Profiles on u.Id equals p.AppUserId
                                     where u.Email.ToLower().Trim() == request.SignInDto.Email.ToLower().Trim()
                                     select new
                                     {
                                         User = u,
                                         RoleName = r.Name,
                                         Profile = p
                                     }).FirstOrDefaultAsync(cancellationToken);


                if (account == null)
                {
                    return Result<AdminUserDto>.Failure("User doesn't exist.");
                }

                AppUser user = account.User;

                if (!await _userManager.CheckPasswordAsync(user, request.SignInDto.Password))
                {
                    return Result<AdminUserDto>.Failure("Invalid credentials.");
                }

                var token = await _tokenService.CreateToken(user);

                if (token == null)
                {
                    return Result<AdminUserDto>.Failure("Couldn't sign in.");
                }

                var response = new AdminUserDto
                {
                    Token = token,
                };

                return Result<AdminUserDto>.Success(response);
            }



        }
    }
}
