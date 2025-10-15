using Application.Core;
using Application.DTOs;
using Application.Interfaces;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Persistence;

namespace Application.Portal.Calendar
{
    public class DeletePublicHoliday
    {
        public class Command : IRequest<Result<string>>
        {
            public int Id { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<string>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                var publicHoliday = await _context.PublicHolidays.FindAsync([request.Id], cancellationToken);

                if (publicHoliday == null)
                {
                    return Result<string>.Failure("Couldn't find holiday");
                }

                _context.PublicHolidays.Remove(publicHoliday);
                await _context.SaveChangesAsync(cancellationToken);

                return Result<string>.Success("Holiday deleted successfully!");
            }
        }
    }
}
