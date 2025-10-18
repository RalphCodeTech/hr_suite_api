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

namespace Application.Mobile.Accounts
{
    public class GetUserBalances
    {
        public class Query : IRequest<Result<LeaveBalanceDto>>
        {
            public string Id { get; set; }
        }


        public class Handler : IRequestHandler<Query, Result<LeaveBalanceDto>>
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

            public async Task<Result<LeaveBalanceDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var user = await _context.Profiles
                    .Where(x => x.AppUserId == request.Id)
                    .Select(x => new LeaveBalanceDto
                    {
                        Annual = (double)x.LeaveBalance,
                        Sick = (double)x.SickBalance
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (user == null)
                    return Result<LeaveBalanceDto>.Failure("User not found");

                return Result<LeaveBalanceDto>.Success(user);
            }
        }

    }
}