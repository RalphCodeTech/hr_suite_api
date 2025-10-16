using Application.Core;
using Application.DTOs;
using Application.Files;
using Application.Interfaces;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Persistence;
using Serilog;
using System.Globalization;
using Utilities;

namespace Application.Mobile.Requests
{
    public class CreateRequest
    {
        public class Command : IRequest<Result<int>>
        {
            public CreateRequestDto requestDto;
        }


        public class Handler : IRequestHandler<Command, Result<int>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<Result<int>> Handle(Command request, CancellationToken cancellationToken)
            {
                try
                {
                    int managerStatusId = (int)SD.RequestStatus.Pending;
                    int hrStatusId = (int)SD.RequestStatus.Pending;

                    if (request.requestDto.RequestTypeId == (int)SD.RequestTypes.WorkFromHome)
                    {
                        var wfhWeeklyLimit = await _context.CorporateEntities
                            .Where(x => x.Id == 1)
                            .Select(x => x.WfhPerWeek)
                            .FirstOrDefaultAsync(cancellationToken);

                        if (wfhWeeklyLimit > 0)
                        {
                            bool exceedsWeeklyLimit = CheckWeeklyWfhLimit(
                                request.requestDto.FromDate,
                                request.requestDto.ToDate,
                                request.requestDto.IsFromHalfDay,
                                request.requestDto.IsToHalfDay,
                                wfhWeeklyLimit
                            );

                            if (exceedsWeeklyLimit)
                            {
                                managerStatusId = (int)SD.RequestStatus.Pending;
                                hrStatusId = (int)SD.RequestStatus.Pending;
                            }
                            else
                            {
                                managerStatusId = (int)SD.RequestStatus.Accepted;
                                hrStatusId = (int)SD.RequestStatus.Accepted;
                            }
                        }
                    }

                    var newRequest = new Request
                    {
                        ProfileId = request.requestDto.ProfileId,
                        FromDate = request.requestDto.FromDate,
                        ToDate = request.requestDto.ToDate,
                        TotalDays = Math.Round(
                                    (decimal)(
                                        (request.requestDto.ToDate.Date - request.requestDto.FromDate.Date).TotalDays + 1
                                        - (request.requestDto.IsFromHalfDay ? 0.5 : 0)
                                        - (request.requestDto.IsToHalfDay ? 0.5 : 0)
                                    ), 1),
                        RequestDate = request.requestDto.RequestDate,
                        ManagerStatusId = managerStatusId,
                        HrStatusId = hrStatusId,
                        HrResponseDate = request.requestDto.HrResponseDate,
                        ManagerResponseDate = request.requestDto.ManagerResponseDate,
                        Notes = request.requestDto.Notes,
                        HrNotes = request.requestDto.HrNotes,
                        RequestTypeId = request.requestDto.RequestTypeId,
                        IsFromHalfDay = request.requestDto.IsFromHalfDay,
                        IsToHalfDay = request.requestDto.IsToHalfDay,
                    };

                    _context.Requests.Add(newRequest);
                    await _context.SaveChangesAsync(cancellationToken);

                    return Result<int>.Success(newRequest.Id);
                }
                catch (Exception ex)
                {
                    return Result<int>.Failure($"Failed to create request: {ex.Message}");
                }
            }

            private static bool CheckWeeklyWfhLimit(DateTime fromDate, DateTime toDate, bool isFromHalfDay, bool isToHalfDay, int weeklyLimit)
            {
                var currentDate = fromDate.Date;
                var endDate = toDate.Date;

                var weeklyDays = new Dictionary<DateTime, decimal>();

                while (currentDate <= endDate)
                {
                    var dayOfWeek = (int)currentDate.DayOfWeek;
                    var daysToSubtract = dayOfWeek == 0 ? 6 : dayOfWeek - 1;
                    var weekStart = currentDate.AddDays(-daysToSubtract);

                    decimal daysToAdd = 1.0m;

                    if (currentDate == fromDate.Date && isFromHalfDay)
                    {
                        daysToAdd = 0.5m;
                    }
                    else if (currentDate == endDate && isToHalfDay)
                    {
                        daysToAdd = 0.5m;
                    }

                    if (!weeklyDays.ContainsKey(weekStart))
                    {
                        weeklyDays[weekStart] = 0;
                    }
                    weeklyDays[weekStart] += daysToAdd;

                    currentDate = currentDate.AddDays(1);
                }

                foreach (var weekTotal in weeklyDays.Values)
                {
                    if (weekTotal > weeklyLimit)
                    {
                        return true;
                    }
                }

                return false;
            }


        }
    }
}
