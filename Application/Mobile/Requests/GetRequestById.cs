using Application.Core;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;
using static Utilities.SD;

namespace Application.Mobile.Requests
{
    public class GetRequestById
    {
        public class Query : IRequest<Result<RequestDetailsDto>>
        {
            public int Id { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<RequestDetailsDto>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<RequestDetailsDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                string attachment = await _context.RecordsAttachments
                    .Where(x => x.AttachmentTypeId == SD.AttachmentTypes.AdditionalDocuments.ToString() && x.RecordId == request.Id)
                    .Select(x => x.FileURL)
                    .FirstOrDefaultAsync(cancellationToken: cancellationToken);

                var userrequest = await _context.Requests
                                            .Where(x => x.Id == request.Id)
                                            .Include(x => x.Profile)
                                            .Select(x => new RequestDetailsDto
                                            {
                                                Id = x.Id,
                                                Requestor = $"{x.Profile.FirstName} {x.Profile.LastName}",
                                                Manager = $"{x.Profile.Manager.FirstName} {x.Profile.Manager.LastName}" ?? string.Empty,
                                                RequestName = x.RequestType.Name,
                                                FromDate = x.FromDate,
                                                ToDate = x.ToDate,
                                                IsFromAM = x.IsFromAM,
                                                IsToAM = x.IsToAM,
                                                RequestDate = x.RequestDate,
                                                TotalDays = x.TotalDays,
                                                HrResponseDate = x.HrResponseDate,
                                                ManagerResponseDate = x.ManagerResponseDate,
                                                Notes = x.Notes ?? string.Empty,
                                                ManagerNotes = x.ManagerNotes ?? string.Empty,
                                                HrNotes = x.HrNotes ?? string.Empty,
                                                ManagerStatus = x.ManagerStatus.Name,
                                                HrStatus = x.HrStatus.Name,
                                                DocumentUrl = attachment ?? string.Empty
                                            })
                                            .FirstOrDefaultAsync(cancellationToken: cancellationToken);

                if (userrequest == null)
                {
                    return Result<RequestDetailsDto>.Failure("Couldn't fetch your requests.");
                }
                return Result<RequestDetailsDto>.Success(userrequest);

            }

        }
    }
}
