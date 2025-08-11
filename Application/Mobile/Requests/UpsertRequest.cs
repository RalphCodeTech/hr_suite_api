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

namespace Application.Mobile.Requests
{
    public class UpsertRequest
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
                        ManagerStatusId = request.requestDto.ManagerStatusId,
                        HrStatusId = request.requestDto.HrStatusId,
                        HrResponseDate = request.requestDto.HrResponseDate,
                        ManagerResponseDate = request.requestDto.ManagerResponseDate,
                        Notes = request.requestDto.Notes,
                        RequestTypeId = request.requestDto.RequestTypeId,
                        WeekNumber = ISOWeek.GetWeekOfYear(request.requestDto.FromDate),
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


        }
    }
}
