using Application.Core;
using Application.DTOs;
using Application.Interfaces;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Persistence;

namespace Application.Portal.Calendar
{
    public class UpdatePublicHoliday
    {
        public class Command : IRequest<Result<string>>
        {
            public CalendarDto PublicHoliday { get; set; }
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
                var publicHoliday = await _context.PublicHolidays.FindAsync([request.PublicHoliday.Id], cancellationToken);

                if (publicHoliday == null)
                {
                    return Result<string>.Failure("Couldn't find holiday");
                }

                FillData(request.PublicHoliday, publicHoliday);

                _context.PublicHolidays.Update(publicHoliday);
                await _context.SaveChangesAsync(cancellationToken);

                return Result<string>.Success(request.PublicHoliday.Id == 0
                    ? "Holiday added successfully!"
                    : "Holiday updated successfully!");
            }

            public PublicHoliday FillData(CalendarDto request, PublicHoliday publicHoliday)
            {
                publicHoliday.Name = request.Name;
                publicHoliday.Date = request.Date;
                return publicHoliday;
            }

        }
    }
}
