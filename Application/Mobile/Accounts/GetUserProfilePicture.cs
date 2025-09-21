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
using Utilities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.Mobile.Accounts
{
    public class GetUserProfilePicture
    {
        public class Query : IRequest<Result<int>>
        {
            public string UserId { get; set; }
        }


        public class Handler : IRequestHandler<Query, Result<int>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<int>> Handle(Query request, CancellationToken cancellationToken)
            {
                int id = await _context.Profiles.Where(x => x.AppUserId == request.UserId).Select(x => x.Id).FirstOrDefaultAsync(cancellationToken: cancellationToken);

                if (id == 0)
                {
                    return Result<int>.Failure("Couldn't find User");
                }

                string x = SD.AttachmentTypes.Profile.ToString();
                return Result<int>.Success(id);

            }



        }
    }
}
