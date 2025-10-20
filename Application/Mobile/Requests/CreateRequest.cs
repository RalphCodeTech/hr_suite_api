using Application.Abstraction;
using Application.Core;
using Application.DTOs;
using Application.Mobile.Attachments;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;

namespace Application.Mobile.Requests
{
    public class CreateRequest
    {
        public class Command : IRequest<Result<int>>
        {
            public CreateRequestDto RequestDto { get; set; } = null!;
            public IFormFile? FormFile { get; set; }
            public FileDto? FileDto { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<int>>
        {
            private readonly DataContext _context;
            private readonly IMediator _mediator;
            private readonly IFcmService _fcmService;

            public Handler(DataContext context, IMediator mediator, IFcmService fcmService)
            {
                _context = context;
                _mediator = mediator;
                _fcmService = fcmService;
            }

            public async Task<Result<int>> Handle(Command request, CancellationToken cancellationToken)
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    int managerStatusId = (int)SD.RequestStatus.Pending;
                    int hrStatusId = (int)SD.RequestStatus.Pending;

                    var profile = await _context.Profiles
                        .Where(p => p.Id == request.RequestDto.ProfileId)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (profile == null)
                    {
                        return Result<int>.Failure("Couldn't find profile");
                    }


                    var managerToken = await _context.NotificationTokens
                        .Where(nt => nt.ProfileId == profile.ManagerId)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (request.RequestDto.RequestTypeId == (int)SD.RequestTypes.WorkFromHome)
                    {
                        var wfhWeeklyLimit = await _context.CorporateEntities
                            .Where(x => x.Id == 1)
                            .Select(x => x.WfhPerWeek)
                            .FirstOrDefaultAsync(cancellationToken);

                        if (wfhWeeklyLimit > 0)
                        {
                            var existingRequests = await _context.Requests
                                .Where(r =>
                                    r.ProfileId == request.RequestDto.ProfileId &&
                                    r.RequestTypeId == (int)SD.RequestTypes.WorkFromHome &&
                                    (r.FromDate <= request.RequestDto.ToDate && r.ToDate >= request.RequestDto.FromDate))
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

                            var newDate = request.RequestDto.FromDate.Date;
                            while (newDate <= request.RequestDto.ToDate.Date)
                            {
                                bool isHalfDay =
                                    (newDate == request.RequestDto.FromDate.Date && request.RequestDto.IsFromHalfDay) ||
                                    (newDate == request.RequestDto.ToDate.Date && request.RequestDto.IsToHalfDay);

                                wfhDays.Add((newDate, isHalfDay));
                                newDate = newDate.AddDays(1);
                            }

                            bool exceedsWeeklyLimit = CheckWeeklyWfhLimit(wfhDays, wfhWeeklyLimit);

                            if (!exceedsWeeklyLimit)
                            {
                                managerStatusId = (int)SD.RequestStatus.Accepted;
                                hrStatusId = (int)SD.RequestStatus.Accepted;
                            }
                        }
                    }

                    if (request.RequestDto.RequestTypeId == (int)SD.RequestTypes.NSSFStatement ||
                        request.RequestDto.RequestTypeId == (int)SD.RequestTypes.Attestation)
                    {
                        managerStatusId = (int)SD.RequestStatus.NoDecision;
                    }

                    var newRequest = new Request
                    {
                        ProfileId = request.RequestDto.ProfileId,
                        FromDate = request.RequestDto.FromDate,
                        ToDate = request.RequestDto.ToDate,
                        TotalDays = request.RequestDto.RequestTypeId != (int)SD.RequestTypes.NSSFStatement &&
                                    request.RequestDto.RequestTypeId != (int)SD.RequestTypes.Attestation
                            ? Math.Round(
                                (decimal)((request.RequestDto.ToDate.Date - request.RequestDto.FromDate.Date).TotalDays + 1
                                    - (request.RequestDto.IsFromHalfDay ? 0.5 : 0)
                                    - (request.RequestDto.IsToHalfDay ? 0.5 : 0)), 1)
                            : 0,
                        RequestDate = request.RequestDto.RequestDate,
                        ManagerStatusId = managerStatusId,
                        HrStatusId = hrStatusId,
                        HrResponseDate = request.RequestDto.HrResponseDate,
                        ManagerResponseDate = request.RequestDto.ManagerResponseDate,
                        Notes = request.RequestDto.Notes,
                        RequestTypeId = request.RequestDto.RequestTypeId,
                        IsFromHalfDay = request.RequestDto.IsFromHalfDay,
                        IsFromAM = request.RequestDto.IsFromHalfDay == true ? request.RequestDto.IsFromAM : null,
                        IsToHalfDay = request.RequestDto.IsToHalfDay,
                        IsToAM = request.RequestDto.IsToHalfDay == true ? request.RequestDto.IsToAM : null
                    };

                    _context.Requests.Add(newRequest);
                    await _context.SaveChangesAsync(cancellationToken);

                    if (request.FormFile != null && request.FileDto != null)
                    {
                        request.FileDto.RecordId = newRequest.Id;

                        var attachmentResult = await _mediator.Send(new AddOrUpdateRecordAttachments.Command
                        {
                            FileDto = request.FileDto,
                            FormFile = new List<IFormFile> { request.FormFile }
                        }, cancellationToken);

                        if (!attachmentResult.IsSuccess)
                        {
                            await transaction.RollbackAsync(cancellationToken);
                            return Result<int>.Failure(attachmentResult.Error);
                        }
                    }

                    await transaction.CommitAsync(cancellationToken);

                    if (managerToken != null && profile != null)
                    {
                        var data = new NotificationData
                        {
                            Type = "request",
                            Id = newRequest.Id.ToString()
                        };

                        var notificationSent = await _fcmService.SendNotificationAsync(
                            managerToken.FcmToken,
                            "New Request",
                            $"You have received a request from {profile.FirstName} {profile.LastName}",
                            data
                        );

                        if (!notificationSent)
                        {
                            _context.NotificationTokens.Remove(managerToken);
                            await _context.SaveChangesAsync(cancellationToken);
                        }
                    }

                    return Result<int>.Success(newRequest.Id);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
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
