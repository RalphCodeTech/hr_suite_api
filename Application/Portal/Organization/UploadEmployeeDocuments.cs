using Application.Core;
using Application.DTOs;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Helpers;
using static Utilities.SD;

namespace Application.Portal.Organization
{
    public class UploadEmployeeDocuments
    {
        public class Command : IRequest<Result<FileDto>>
        {
            public int EmployeeId { get; set; }
            public string FileName { get; set; }
            public IFormFile File { get; set; }
            public AttachmentTypes FileType { get; set; }
        }

        public class Handler : IRequestHandler<Command, Result<FileDto>>
        {
            private readonly DataContext _context;
            private readonly IMediator _mediator;

            public Handler(DataContext context, IMediator mediator)
            {
                _context = context;
                _mediator = mediator;
            }

            public async Task<Result<FileDto>> Handle(Command request, CancellationToken cancellationToken)
            {
                try
                {
                    RecordsAttachment? existingAttachment = null;

                    var employee = await _context.Profiles.FirstOrDefaultAsync(x => x.Id == request.EmployeeId, cancellationToken);
                    if (employee == null)
                        return Result<FileDto>.Failure("Employee not found");

                    if (request.File == null || request.File.Length == 0)
                        return Result<FileDto>.Failure("File is required");

                    if (AttachmentHelper.ShouldFetchExisting(request.FileType))
                    {
                        existingAttachment = await _context.RecordsAttachments
                            .Where(x => x.RecordId == request.EmployeeId &&
                                        x.AttachmentTypeId == request.FileType.ToString())
                            .FirstOrDefaultAsync(cancellationToken);
                    }

                    var addOrUpdateCommand = new Mobile.Attachments.AddOrUpdateRecordAttachments.Command
                    {
                        FormFile = [request.File],
                        DocumentName = request.FileName,
                        FileDto = new FileDto
                        {
                            Id = existingAttachment?.Id ?? 0,
                            AttachmentType = request.FileType.ToString(),
                            RecordId = request.EmployeeId,
                            RecordTypeId = 0
                        }
                    };

                    var result = await _mediator.Send(addOrUpdateCommand, cancellationToken);

                    return result;
                }
                catch (Exception ex)
                {
                    return Result<FileDto>.Failure($"Failed to upload document: {ex.Message}");
                }
            }


        }
    }
}
