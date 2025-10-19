using Application.DTOs;
using Application.Files;
using Application.Abstraction;
using Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Persistence;
using Persistence.Helpers;
using Serilog;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using Utilities;
using static System.Net.Mime.MediaTypeNames;

namespace Infrastructure.Files
{
    public class FileAccessor : IFileAccessor
    {
        private readonly IConfiguration _configuration;
        private readonly DataContext _context;

        public string StorageRoot => _configuration["FileRootPath"];
        public string FileDirectoryURL => _configuration["FileDirectoryURL"];

        public FileAccessor(IConfiguration configuration, DataContext context)
        {
            _configuration = configuration;
            _context = context;
        }


        public async Task<FileDto> AddRecordAttachments(UploadRecordAttachments uploadRecordAttachments)
        {
            var baseUrl = _configuration["BaseURL"];

            FileDto fileDto = new();
            try
            {
                if (uploadRecordAttachments.FormFiles == null || uploadRecordAttachments.FormFiles.Count == 0)
                    throw new Exception("No Files Selected");

                List<FilesStatus> fileStatuses = new();
                foreach (IFormFile formFile in uploadRecordAttachments.FormFiles)
                {
                    var fileStatus = await UploadFile(formFile, uploadRecordAttachments.AttachmentType);

                    RecordsAttachment recordsAttachment = new()
                    {
                        RecordId = uploadRecordAttachments.RecordId,
                        FileURL = fileStatus.Url,
                        DocumentName = uploadRecordAttachments.DocumentName,
                        ThumbnailURL = fileStatus.ThumbnailUrl,
                        FilePath = fileStatus.Path,
                        FileName = fileStatus.Name,
                        MediaTypeId = (int)Enum.Parse<SD.MediaTypes>(
                                        Path.GetExtension(uploadRecordAttachments.FormFiles[0].FileName).TrimStart('.').ToLowerInvariant()),
                        AttachmentTypeId = uploadRecordAttachments.AttachmentType,
                        CreateDate = DateTime.Now
                    };

                    await _context.AddAsync(recordsAttachment);
                    await _context.SaveChangesAsync();

                    fileDto = new FileDto()
                    {
                        Id = recordsAttachment.Id,
                        RecordId = recordsAttachment.RecordId,
                        AttachmentType = recordsAttachment.AttachmentTypeId,
                        FileUrl = baseUrl + recordsAttachment.FileURL,

                    };

                    fileStatuses.Add(fileStatus);

                }
            }
            catch (Exception)
            {

            }
            return fileDto;
        }



        public async Task<FilesStatus> UploadFile(IFormFile fileUpload, string attachmentType)
        {
            return await UploadPartialFileAsync(fileUpload, attachmentType);
        }
        public async Task<FilesStatus> UploadMobFile(FileInfo fileUpload, string attachmentType)
        {
            var filePaths = new List<string>();
            List<FilesStatus> fileStatuses = new();

            return await UploadPartialFileMobAsync(fileUpload, attachmentType);
        }


        // Upload partial file
        private async Task<FilesStatus> UploadPartialFileAsync(IFormFile file, string attachmentType)
        {
            var inputStream = file.OpenReadStream();

            string RandomFileName = AttachmentHelper.UsesOriginalFileName(attachmentType)
                                    ? attachmentType.ToLower()
                                    : Path.GetRandomFileName();

            string FileNameWithExt = AttachmentHelper.UsesOriginalFileName(attachmentType)
                ? RandomFileName + Path.GetExtension(file.FileName)
                : RandomFileName + "." + Path.GetExtension(file.FileName);

            string OriginalImagePath = StorageRoot + "\\" + FileNameWithExt;
            string OriginalFileURL = FileDirectoryURL + "/" + FileNameWithExt;
            string ThumbnailFileURL = FileDirectoryURL + "/" + RandomFileName + "thumbnail." + Path.GetExtension(file.FileName);
            string ThumbnailImagePath = StorageRoot + "\\" + RandomFileName + "thumbnail." + Path.GetExtension(file.FileName);

            var attachmentTypeData = _context.Sys_AttachmentTypes
                                            .Where(c => c.Type.ToLower() == attachmentType.ToLower())
                                            .FirstOrDefault();


            //CREATE THE ORGANISATION REPOSITORY IF IT DOESNT EXIST
            bool exists = Directory.Exists(StorageRoot);
            if (!exists)
                System.IO.Directory.CreateDirectory(StorageRoot);

            using (var stream = File.Create(OriginalImagePath))
            {
                await file.CopyToAsync(stream);
            }

            if (attachmentTypeData?.ThumbnailDimensions != null)
                CreateThumbnailImage(OriginalImagePath, ThumbnailImagePath);

            else if (attachmentTypeData?.ThumbnailDimensions == null)
                ThumbnailFileURL = null;

            return new FilesStatus(new FileInfo(OriginalImagePath), OriginalFileURL, ThumbnailFileURL, _context);
        }

        private async Task<FilesStatus> UploadPartialFileMobAsync(FileInfo fileInfo, string attachmentType)
        {
            string OriginalFileName = fileInfo.Name;
            string RandomFileName = Path.GetRandomFileName();
            string FileNameWithExt = RandomFileName + Path.GetExtension(OriginalFileName);

            string OriginalImagePath = Path.Combine(StorageRoot, FileNameWithExt);
            string OriginalFileURL = FileDirectoryURL + "/" + FileNameWithExt;
            string ThumbnailFileURL = FileDirectoryURL + "/" + RandomFileName + "thumbnail" + Path.GetExtension(OriginalFileName);
            string ThumbnailImagePath = Path.Combine(StorageRoot, RandomFileName + "thumbnail" + Path.GetExtension(OriginalFileName));

            var attachmentTypeData = _context.Sys_AttachmentTypes
                                             .Where(c => c.Type.ToLower() == attachmentType.ToLower())
                                             .FirstOrDefault();

            // CREATE THE ORGANIZATION REPOSITORY IF IT DOESN'T EXIST
            bool exists = Directory.Exists(StorageRoot);
            if (!exists)
                System.IO.Directory.CreateDirectory(StorageRoot);

            // Copy the file to the destination
            fileInfo.CopyTo(OriginalImagePath, true);

            if (attachmentTypeData.ThumbnailDimensions != null)
                CreateThumbnailImage(OriginalImagePath, ThumbnailImagePath);
            else
                ThumbnailFileURL = null;

            return new FilesStatus(new FileInfo(OriginalImagePath), OriginalFileURL, ThumbnailFileURL, _context);
        }

        private static void CreateThumbnailImage(string originalImagePath, string thumbnailImagePath)
        {

            using (var thumbImage = SixLabors.ImageSharp.Image.Load(originalImagePath))
            {
                thumbImage.Mutate(i => i.Resize(new ResizeOptions
                {
                    Size = new Size(300, 300),
                    Mode = ResizeMode.Crop
                }));

                thumbImage.SaveAsJpeg(thumbnailImagePath);
            }

        }


        public void DeleteFile(string filePath)
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        public async Task<RecordsAttachment> GetRecordAttachment(int RecordId, string AttachmentType)
        {

            var recordAttachment = await _context.RecordsAttachments.Include(x => x.MediaType).FirstOrDefaultAsync(x => x.RecordId == RecordId && x.AttachmentTypeId == AttachmentType);

            return recordAttachment;
        }


    }
}
