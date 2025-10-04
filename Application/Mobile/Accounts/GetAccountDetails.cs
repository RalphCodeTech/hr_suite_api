using Application.Core;
using Application.DTOs;
using Application.Interfaces;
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
    public class GetAccountDetails
    {
        public class Query : IRequest<Result<AccountDetailsDto>>
        {
            public string Id { get; set; }
        }


        public class Handler : IRequestHandler<Query, Result<AccountDetailsDto>>
        {
            private readonly DataContext _context;

            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<AccountDetailsDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var profile = await _context.Profiles
                    .Where(p => p.AppUserId == request.Id)
                    .Select(p => new AccountDetailsDto
                    {
                        Email = p.Email,
                        MobileNumber = p.MobileNumber,
                        Position = p.Position,
                        Department = p.Department.Name,
                        Manager = $"{p.Manager.FirstName} {p.Manager.LastName}",
                        ContractStartDate = p.ContractStartDate,
                        ProfilePicture = _context.RecordsAttachments
                                                .Where(a => a.RecordId == p.Id && a.AttachmentTypeId == "Profile")
                                                .OrderByDescending(a => a.Id)
                                                .Select(a => a.FileName)
                                                .FirstOrDefault() ?? string.Empty,
                        AnnualLeaveBalance = (double)p.LeaveBalance,
                        SickLeaveBalance = (double)p.SickBalance,


                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (profile == null)
                    return Result<AccountDetailsDto>.Failure("User not found");

                return Result<AccountDetailsDto>.Success(profile);
            }
        }
    }
}