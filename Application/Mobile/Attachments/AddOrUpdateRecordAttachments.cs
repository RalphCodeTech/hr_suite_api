using Application.Abstraction;
using Application.Core;
using Application.DTOs;
using Application.Files;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Mobile.Attachments
{
    public class AddOrUpdateRecordAttachments
    {
        public class Command : IRequest<Result<FileDto>>
        {
            public List<IFormFile> FormFile { get; set; }
            public string? DocumentName { get; set; }
            public FileDto FileDto { get; set; }
        }


        public class Handler : IRequestHandler<Command, Result<FileDto>>
        {
            private readonly DataContext _context;
            private readonly IFileAccessor _fileAccessor;
            private FileDto ImageDtoResult { get; set; }
            public UploadRecordAttachments uploadRecordAttachments { get; set; }
            private readonly IConfiguration _configuration;
            public Handler(DataContext context, IFileAccessor fileAccessor, IConfiguration configuration)
            {
                _context = context;
                _fileAccessor = fileAccessor;
                _configuration = configuration;
            }

            public async Task<Result<FileDto>> Handle(Command request, CancellationToken cancellationToken)
            {
                string baseUrl = _configuration["BaseURL"];
                try
                {
                    var uploadAttachments = new UploadRecordAttachments()
                    {
                        Id = request.FileDto.Id,
                        DocumentName = request.DocumentName ?? null,
                        AttachmentType = request.FileDto.AttachmentType,
                        RecordId = request.FileDto.RecordId,
                        RecordTypeId = request.FileDto.RecordTypeId,
                        FormFiles = request.FormFile,

                    };

                    if (request.FileDto.Id == 0)
                    {
                        var imageDtoResult = await _fileAccessor.AddRecordAttachments(uploadAttachments);

                        return Result<FileDto>.Success(imageDtoResult, "Attachment added successfully");
                    }
                    else
                    {
                        var recordAttachment = await _context.RecordsAttachments.FirstOrDefaultAsync(x => x.Id == request.FileDto.Id);

                        if (recordAttachment is null)
                            return Result<FileDto>.Failure("Attachment not found");

                        _fileAccessor.DeleteFile(recordAttachment.FilePath);
                        _context.RecordsAttachments.Remove(recordAttachment);
                        await _context.SaveChangesAsync(cancellationToken);

                        var imageDtoResult = await _fileAccessor.AddRecordAttachments(uploadAttachments);

                        return Result<FileDto>.Success(imageDtoResult, "Updated Successfully");
                    }
                }
                catch (Exception ex)
                {
                    return Result<FileDto>.Failure("Failed to save attachment");

                }
            }


        }
    }
}
