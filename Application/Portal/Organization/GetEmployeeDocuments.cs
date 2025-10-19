using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.Linq;
using static Utilities.SD;

namespace Application.Portal.Organization
{
    public class GetEmployeeDocuments
    {
        public class Query : IRequest<Result<List<EmployeeDocumentsDto>>>
        {
            public int Id { get; set; }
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
                var validTypes = OrderedAttachmentTypes[Array.IndexOf(OrderedAttachmentTypes, "CV")..(Array.IndexOf(OrderedAttachmentTypes, "NDA") + 1)].ToList();

                var attachments = await _context.RecordsAttachments
                    .Where(r => validTypes.Contains(r.AttachmentTypeId))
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
