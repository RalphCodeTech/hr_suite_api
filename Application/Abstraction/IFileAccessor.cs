using Application.DTOs;
using Application.Files;
using Domain;

namespace Application.Abstraction
{
    public interface IFileAccessor
    {
        Task<FileDto> AddRecordAttachments(UploadRecordAttachments recordsAttachment);
        void DeleteFile(string filePath);
        Task<RecordsAttachment> GetRecordAttachment(int RecordId, string AttachmentType);
    }
}