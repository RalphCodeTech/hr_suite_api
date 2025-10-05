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
    public class UpdateRequest
    {
        public class Command : IRequest<Result<int>>
        {
            public UpdateRequestDto RequestDto;
            public string UserId;
            public string Role;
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
                using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var ExistingRequest = await _context.Requests.FindAsync([request.RequestDto.Id], cancellationToken: cancellationToken);

                    if (ExistingRequest == null)
                    {
                        return Result<int>.Failure("Request does not exist");
                    }

                    if (request.Role == SD.Role_Admin)
                    {
                        ExistingRequest.HrStatusId = request.RequestDto.IsApproved ? (int)SD.RequestStatus.Accepted : (int)SD.RequestStatus.Rejected;
                        ExistingRequest.HrNotes = request.RequestDto.Comment;
                        ExistingRequest.ManagerStatusId = ExistingRequest.ManagerStatusId == (int)SD.RequestStatus.Pending ?
                            (request.RequestDto.IsApproved ? (int)SD.RequestStatus.Accepted : (int)SD.RequestStatus.Rejected) :
                            ExistingRequest.ManagerStatusId;


                        var profile = await _context.Profiles.FirstOrDefaultAsync(
                              p => p.Id == ExistingRequest.ProfileId,
                              cancellationToken: cancellationToken);

                        if (profile == null)
                        {
                            return Result<int>.Failure("Profile does not exist");
                        }

                        if (request.RequestDto.IsApproved)
                        {
                            if (ExistingRequest.RequestTypeId == (int)SD.RequestTypes.Annual)
                            {
                                profile.LeaveBalance -= ExistingRequest.TotalDays;
                            }
                            else if (ExistingRequest.RequestTypeId == (int)SD.RequestTypes.Sick)
                            {
                                profile.SickBalance -= ExistingRequest.TotalDays;
                            }
                        }
                        _context.Requests.Update(ExistingRequest);
                        _context.Profiles.Update(profile);

                        await _context.SaveChangesAsync(cancellationToken);
                        await transaction.CommitAsync(cancellationToken);
                        return Result<int>.Success(1);
                    }

                    
                    ExistingRequest.ManagerStatusId = request.RequestDto.IsApproved ? (int)SD.RequestStatus.Accepted : (int)SD.RequestStatus.Rejected;
                    ExistingRequest.Notes = request.RequestDto.Comment;


                    _context.Requests.Update(ExistingRequest);


                    await _context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);


                    return Result<int>.Success(1);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Result<int>.Failure($"Failed to update request: {ex.Message}");
                }
            }


        }
    }
}
