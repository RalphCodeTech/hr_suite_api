using Application.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;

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
