using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.Collections.Generic;
using Utilities;

namespace Application.Mobile.Feed
{
    public class DeletePost
    {
        public class Command : IRequest<Result<int>>
        {
            public int Id { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<int>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<int>> Handle(Command request, CancellationToken cancellationToken)
            {
                var post = await _context.Feeds.FindAsync(request.Id);

                if (post == null)
                {
                    return Result<int>.Failure("Couldn't Find Post");
                }

                _context.Feeds.Remove(post);
                await _context.SaveChangesAsync();

                return Result<int>.Success(1);
            }

        }
    }
}
