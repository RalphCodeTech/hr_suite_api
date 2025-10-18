using Application.Core;
using Application.DTOs;
using Application.Abstraction;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Portal.Calendar
{
    public class CreatePublicHoliday
    {
        public class Command : IRequest<Result<string>>
        {
            public string UserId { get; set; }
            public CalendarDto PublicHoliday { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<string>>
        {
            private readonly DataContext _context;
            private readonly IFcmService _fcmService;
            public Handler(DataContext dataContext, IFcmService fcmService)
            {
                _context = dataContext;
                _fcmService = fcmService;
            }

            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                if (request?.PublicHoliday == null)
                    return Result<string>.Failure("Couldn't find holiday");

                bool isNew = request.PublicHoliday.Id == 0;

                var publicHoliday = isNew
                    ? new PublicHoliday()
                    : await _context.PublicHolidays.FindAsync([request.PublicHoliday.Id], cancellationToken);

                if (!isNew && publicHoliday == null)
                    return Result<string>.Failure("Holiday not found for update.");

                publicHoliday = FillData(request.PublicHoliday, publicHoliday);

                if (isNew)
                    await _context.PublicHolidays.AddAsync(publicHoliday, cancellationToken);
                else
                    _context.PublicHolidays.Update(publicHoliday);

                await _context.SaveChangesAsync(cancellationToken);

                // Only send notification if it's newly added
                if (isNew)
                {
                    var fcmTokens = await _context.NotificationTokens.Where(nt => nt.IsActive == true).Select(nt => nt.FcmToken).ToListAsync();
                    var tasks = fcmTokens.Select(fcmToken => _fcmService.SendNotificationAsync(
                        fcmToken,
                        "New Public Holiday!",
                        $"CODE Technologies will be celebrating {publicHoliday.Name} on {publicHoliday.Date}"
                    ));

                    await Task.WhenAll(tasks);
                }

                return Result<string>.Success(isNew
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
