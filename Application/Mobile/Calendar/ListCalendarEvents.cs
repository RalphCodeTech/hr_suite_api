using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.Collections.Generic;
using Utilities;

namespace Application.Mobile.Calendar
{
    public class ListCalendarEvents
    {
        public class Query : IRequest<Result<List<CalendarDto>>>
        {
            public string Id { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<List<CalendarDto>>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<List<CalendarDto>>> Handle(Query request, CancellationToken cancellationToken)
            {

                var rawEvents = await (
    from ph in _context.PublicHolidays
    where ph.Date.Year >= (DateTime.Now.Year - 1)
    select new
    {
        ph.Id,
        ph.Name,
        Date = (DateOnly?)ph.Date,
        Type = (int)SD.CalendarEventType.Holiday,
        From = (DateTime?)null,
        To = (DateTime?)null
    }
).Concat(
    from lr in _context.Requests
    join lt in _context.Sys_RequestType on lr.RequestTypeId equals lt.Id
    where lr.HrStatusId == (int)SD.RequestStatus.Accepted && lr.ProfileId == _context.Profiles
        .Where(p => p.AppUserId == request.Id)
        .Select(p => p.Id)
        .FirstOrDefault()
    select new
    {
        lr.Id,
        lt.Name,
        Date = (DateOnly?)null,
        // Properly assign Type based on RequestTypeId
        Type = lr.RequestTypeId == (int)SD.RequestTypes.WorkFromHome
            ? (int)SD.CalendarEventType.Wfh
            : (int)SD.CalendarEventType.Leave,
        From = (DateTime?)lr.FromDate,
        To = (DateTime?)lr.ToDate
    }
).ToListAsync(cancellationToken);

                var calendarEvents = new List<CalendarDto>();

                foreach (var evt in rawEvents)
                {
                    if (evt.Type != (int)SD.CalendarEventType.Holiday && evt.From.HasValue && evt.To.HasValue)
                    {
                        var start = evt.From.Value.Date;
                        var end = evt.To.Value.Date;
                        if (end < start) (start, end) = (end, start);

                        for (var date = start; date <= end; date = date.AddDays(1))
                        {
                            calendarEvents.Add(new CalendarDto
                            {
                                Id = evt.Id,
                                Name = evt.Name,
                                Date = DateOnly.FromDateTime(date),
                                Type = evt.Type
                            });
                        }
                    }
                    else if (evt.Date.HasValue)
                    {
                        calendarEvents.Add(new CalendarDto
                        {
                            Id = evt.Id,
                            Name = evt.Name,
                            Date = evt.Date.Value,
                            Type = evt.Type
                        });
                    }
                }

                var sorted = calendarEvents.OrderBy(e => e.Date).ToList();

                return Result<List<CalendarDto>>.Success(sorted);

            }

        }
    }
}




//using Application.Core;
//using Application.DTOs;
//using Domain;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using Persistence;
//using System.Collections.Generic;
//using Utilities;

//namespace Application.Mobile.Calendar
//{
//    public class ListCalendarEvents
//    {
//        public class Query : IRequest<Result<List<CalendarDto>>>
//        {
//            public string Id { get; set; }
//        }

//        public class Handler : IRequestHandler<Query, Result<List<CalendarDto>>>
//        {
//            private readonly DataContext _context;
//            public Handler(DataContext dataContext)
//            {
//                _context = dataContext;
//            }

//            public async Task<Result<List<CalendarDto>>> Handle(Query request, CancellationToken cancellationToken)
//            {
//                List<CalendarDto> calendarEvents = await
//    _context.PublicHolidays
//        .Where(x => x.Date.Year >= (DateTime.Now.Year - 1))
//        .Select(x => new CalendarDto
//        {
//            Id = x.Id,
//            Name = x.Name,
//            FromDate = x.Date,
//            ToDate = x.Date,
//            Type = (int)SD.CalendarEventType.Holiday
//        })
//    .Concat(
//        _context.LeaveRequests
//            .Where(x => x.FromDate.Year >= (DateTime.Now.Year - 1) && x.ProfileId == _context.Profiles
//                                                .Where(p => p.AppUserId == request.Id)
//                                                .Select(p => p.Id)
//                                                .FirstOrDefault())
//            .Select(x => new CalendarDto
//            {
//                Id = x.Id,
//                Name = x.Reason, // Adjust field name if needed
//                FromDate = DateOnly.FromDateTime(x.FromDate),
//                ToDate = DateOnly.FromDateTime(x.ToDate),
//                Type = (int)SD.CalendarEventType.Leave
//            })
//    )
//    .OrderBy(x => x.FromDate)
//    .ToListAsync(cancellationToken);


//                if (calendarEvents == null)
//                {
//                    return Result<List<CalendarDto>>.Failure("Couldn't fetch holidays");
//                }

//                return Result<List<CalendarDto>>.Success(calendarEvents);
//            }
//        }
//    }
//}
