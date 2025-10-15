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
    public class GetPublicHolidays
    {
        public class Query : IRequest<Result<List<UpsertCalendarDto>>>
        {
        }

        public class Handler : IRequestHandler<Query, Result<List<UpsertCalendarDto>>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<List<UpsertCalendarDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var holiday = await _context.PublicHolidays
                    .Select(h => new UpsertCalendarDto
                    {
                        Id = h.Id,
                        Name = h.Name,
                        Date = h.Date.ToString(),
                    })
                    .ToListAsync(cancellationToken);

                return Result<List<UpsertCalendarDto>>.Success(holiday);

            }

        }
    }
}