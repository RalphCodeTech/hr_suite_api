using Application.Core;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;

namespace Application.Mobile.Requests
{
    public class DeleteRequest
    {
        public class Command : IRequest<Result<string>>
        {
            public int Id { get; set; }
            public string UserId;
            public string Role;
        }


        public class Handler : IRequestHandler<Command, Result<string>>
        {
            private readonly DataContext _context;

            public Handler(DataContext context)
            {
                _context = context;
            }

            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var employeeRequest = await _context.Requests.Include(r => r.Profile)
                                                    .Where(r => r.Id == request.Id).FirstOrDefaultAsync();

                    if (employeeRequest == null)
                    {
                        return Result<string>.Failure("Request does not exist");
                    }

                    if (request.Role != SD.Role_Admin && employeeRequest.Profile.AppUserId != request.UserId)
                    {
                        return Result<string>.Failure("You are not allowed to delete this request");
                    }

                    switch (employeeRequest.RequestTypeId)
                    {
                        default:
                            break;

                        case (int)SD.RequestTypes.Annual:
                            employeeRequest.Profile.LeaveBalance += employeeRequest.TotalDays;
                            break;

                        case (int)SD.RequestTypes.Sick:
                            employeeRequest.Profile.SickBalance += employeeRequest.TotalDays;
                            break;
                    }
                    ;



                    _context.Requests.Remove(employeeRequest);


                    await _context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);


                    return Result<string>.Success("Request deleted successfully");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Result<string>.Failure($"Failed to update request: {ex.Message}");
                }
            }


        }
    }
}
