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
                            var existingRequests = await _context.Requests
                                .Where(r =>
                                    r.ProfileId == request.requestDto.ProfileId &&
                                    r.RequestTypeId == (int)SD.RequestTypes.WorkFromHome &&
                                    (
                                        (r.FromDate <= request.requestDto.ToDate && r.ToDate >= request.requestDto.FromDate)
                                    ))
                                .ToListAsync(cancellationToken);

                            var wfhDays = new List<(DateTime date, bool isHalfDay)>();

                            foreach (var req in existingRequests)
                            {
                                var date = req.FromDate.Date;
                                while (date <= req.ToDate.Date)
                                {
                                    bool isHalfDay =
                                        (date == req.FromDate.Date && req.IsFromHalfDay) ||
                                        (date == req.ToDate.Date && req.IsToHalfDay);

                                    wfhDays.Add((date, isHalfDay));
                                    date = date.AddDays(1);
                                }
                            }

                            var newDate = request.requestDto.FromDate.Date;
                            while (newDate <= request.requestDto.ToDate.Date)
                            {
                                bool isHalfDay =
                                    (newDate == request.requestDto.FromDate.Date && request.requestDto.IsFromHalfDay) ||
                                    (newDate == request.requestDto.ToDate.Date && request.requestDto.IsToHalfDay);

                                wfhDays.Add((newDate, isHalfDay));
                                newDate = newDate.AddDays(1);
                            }

                            bool exceedsWeeklyLimit = CheckWeeklyWfhLimit(wfhDays, wfhWeeklyLimit);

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

                    if(request.requestDto.RequestTypeId == (int)SD.RequestTypes.NSSFStatement || request.requestDto.RequestTypeId == (int)SD.RequestTypes.Attestation)
                    {
                        managerStatusId = (int)SD.RequestStatus.NoDecision;
                    }

                    var newRequest = new Request
                    {
                        ProfileId = request.requestDto.ProfileId,
                        FromDate = request.requestDto.FromDate,
                        ToDate = request.requestDto.ToDate,
                        TotalDays = request.requestDto.RequestTypeId != (int)SD.RequestTypes.NSSFStatement &&
                                    request.requestDto.RequestTypeId != (int)SD.RequestTypes.Attestation ? Math.Round(
                            (decimal)(
                                (request.requestDto.ToDate.Date - request.requestDto.FromDate.Date).TotalDays + 1
                                - (request.requestDto.IsFromHalfDay ? 0.5 : 0)
                                - (request.requestDto.IsToHalfDay ? 0.5 : 0)
                            ), 1) : 0,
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


            private static bool CheckWeeklyWfhLimit(List<(DateTime date, bool isHalfDay)> wfhDays, int weeklyLimit)
            {
                var weeklyTotals = new Dictionary<DateTime, decimal>();

                foreach (var (date, isHalfDay) in wfhDays)
                {
                    var dayOfWeek = (int)date.DayOfWeek;
                    var daysToSubtract = dayOfWeek == 0 ? 6 : dayOfWeek - 1;
                    var weekStart = date.AddDays(-daysToSubtract).Date;

                    decimal daysToAdd = isHalfDay ? 0.5m : 1.0m;

                    if (!weeklyTotals.ContainsKey(weekStart))
                        weeklyTotals[weekStart] = 0;

                    weeklyTotals[weekStart] += daysToAdd;
                }

                return weeklyTotals.Values.Any(total => total > weeklyLimit);
            }



        }
    }
}
