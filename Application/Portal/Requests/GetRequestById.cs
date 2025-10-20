using Application.Core;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;
using static Utilities.SD;

namespace Application.Portal.Requests
{
    public class GetRequestById
    {
        public class Query : IRequest<Result<RequestDetailsPortalDto>>
        {
            public int Id { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<RequestDetailsPortalDto>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<RequestDetailsPortalDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                string attachment = await _context.RecordsAttachments
                    .Where(x => x.AttachmentTypeId == SD.AttachmentTypes.AdditionalDocuments.ToString() && x.RecordId == request.Id)
                    .Select(x => x.FileURL)
                    .FirstOrDefaultAsync(cancellationToken: cancellationToken);

                var userrequest = await _context.Requests
                                            .Where(x => x.Id == request.Id)
                                            .Include(x => x.Profile)
                                            .Select(x => new RequestDetailsPortalDto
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
                                                CreatedDate = x.CreatedDate,
                                                RequestorEmail = x.Profile.Email,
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
                    return Result<RequestDetailsPortalDto>.Failure("Couldn't fetch your requests.");
                }
                return Result<RequestDetailsPortalDto>.Success(userrequest);

            }

        }
    }
}
