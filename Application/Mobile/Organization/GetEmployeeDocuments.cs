using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.Linq;
using Utilities;
using static Utilities.SD;

namespace Application.Mobile.Organization
{
    public class GetEmployeeDocuments
    {
        public class Query : IRequest<Result<List<EmployeeDocumentsDto>>>
        {
            public int Id { get; set; }
            public int RequestorId { get; set; }
            public string Role { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<List<EmployeeDocumentsDto>>>
        {
            private readonly DataContext _context;

            public Handler(DataContext dataContext)
            {
                _context = dataContext;
            }

            public async Task<Result<List<EmployeeDocumentsDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                if (!(request.Role == SD.Role_Admin || request.Role == SD.Role_CEO || request.RequestorId == request.Id))
                {
                    return Result<List<EmployeeDocumentsDto>>.Failure("Can't access this information");
                }

                var validTypes = OrderedAttachmentTypes[Array.IndexOf(OrderedAttachmentTypes, "CV")..(Array.IndexOf(OrderedAttachmentTypes, "NDA") + 1)].ToList();

                var attachments = await _context.RecordsAttachments
                    .Where(r => validTypes.Contains(r.AttachmentTypeId) && r.RecordId == request.Id && !string.IsNullOrEmpty(r.FileURL))
                    .Select(r => new EmployeeDocumentsDto
                    {
                        Document = r.FileName,
                        Type = r.AttachmentTypeId,
                        FileName = r.DocumentName ?? string.Empty
                    })
                    .ToListAsync(cancellationToken);


                return Result<List<EmployeeDocumentsDto>>.Success(attachments);
            }

            private static readonly string[] OrderedAttachmentTypes =
                Enum.GetNames<AttachmentTypes>();
        }
    }
}
