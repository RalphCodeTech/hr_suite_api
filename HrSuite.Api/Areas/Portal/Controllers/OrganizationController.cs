using Application.Core;
using Application.DTOs;
using Application.Mobile.Attachments;
using Application.Portal.Organization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Utilities;
using static Utilities.SD;

namespace HrSuite.Api.Areas.Portal.Controllers
{
    public class OrganizationController : BaseApiController
    {
        private readonly DataContext _context;
        public OrganizationController(DataContext dataContext)
        {
            _context = dataContext;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetOrganization([FromQuery] PagingParams pagingParams, string? Keyword)
        {
            return HandlePagedResult(await Mediator.Send(new GetOrganization.Query { Params = pagingParams, Keyword = Keyword}));
        }

        [AllowAnonymous]
        [HttpGet("departments")]
        public async Task<IActionResult> GetAllDepartments()
        {
            return HandleResult(await Mediator.Send(new GetDepartments.Query { }));
        }

        [AllowAnonymous]
        [HttpPut("departments")]
        public async Task<IActionResult> UpdateDepartment(OptionDto dto)
        {
            return HandleResult(await Mediator.Send(new UpdateDepartment.Command { dto = dto }));
        }

        [AllowAnonymous]
        [HttpGet("corporate-entity")]
        public async Task<IActionResult> GetCorporateEntity()
        {
            return HandleResult(await Mediator.Send(new GetCorporateEntity.Query { }));
        }

        [AllowAnonymous]
        [HttpPut("corporate-entity")]
        public async Task<IActionResult> UpdateCorporateEntity(CorporateEntityDto dto)
        {
            return HandleResult(await Mediator.Send(new UpdateCorporateEntity.Command { dto = dto }));
        }

        [AllowAnonymous]
        [HttpGet("managers")]
        public async Task<IActionResult> GetManagers()
        {
            return HandleResult(await Mediator.Send(new GetManagers.Query { }));
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            return HandleResult(await Mediator.Send(new GetEmployeeDetails.Query { UserRole = Role, Id = id }));
        }

        [AllowAnonymous]
        [HttpPost("update-employee/{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
        {
            return HandleResult(await Mediator.Send(new UpdateEmployeeDetails.Command { Id = id, Dto = dto }));
        }

        [AllowAnonymous]
        [HttpPost("upload-document")]
        public async Task<IActionResult> UploadHandbook([FromForm] IFormFile file, [FromForm] string type)
        {
            if (file == null || file.Length == 0)
                return BadRequest("The file field is required.");

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest("File size cannot exceed 5MB.");

            if (!file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Only PDF files are allowed.");


            int attachmentId = await _context.RecordsAttachments
                .Where(x => x.AttachmentTypeId == "Handbook")
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            var renamedFile = new FormFile(file.OpenReadStream(), 0, file.Length, "file", "handbook.pdf")
            {
                Headers = file.Headers,
                ContentType = "application/pdf"
            };

            var fileDto = new FileDto
            {
                Id = attachmentId,
                FileUrl = "",
                AttachmentType = type,
                RecordId = 0,
                RecordTypeId = 0,
            };

            var result = await Mediator.Send(new AddOrUpdateRecordAttachments.Command
            {
                FileDto = fileDto,
                FormFile = [renamedFile]
            });

            return HandleResult(result);
        }

        [AllowAnonymous]
        [HttpGet("{id}/documents")]
        public async Task<IActionResult> GetEmployeeDocuments(int id)
        {
            return HandleResult(await Mediator.Send(new GetEmployeeDocuments.Query { Id = id, RequestorId = int.Parse(ProfileId), Role = Role }));
        }

        [Authorize(Roles = Role_Admin)]
        [HttpPost("documents/delete")]
        public async Task<IActionResult> DeleteEmployeeDocument(string FileName)
        {
            return HandleResult(await Mediator.Send(new DeleteEmployeeDocument.Command { FileName = FileName }));
        }

        [AllowAnonymous]
        [HttpPost("{id}/documents")]
        public async Task<IActionResult> UploadEmployeeDocuments(int id)
        {
            try
            {
                var form = await Request.ReadFormAsync();

                IFormFile? file = form.Files?.FirstOrDefault();
                if (file == null || file.Length == 0)
                    return BadRequest("File is required");

                var fileTypeString = form["fileType"];
                if (string.IsNullOrWhiteSpace(fileTypeString))
                    return BadRequest("File type is required");

                if (!int.TryParse(fileTypeString, out int fileTypeValue))
                    return BadRequest("Invalid file type format");

                var FileName = form["fileName"];

                var result = await Mediator.Send(new UploadEmployeeDocuments.Command
                {
                    EmployeeId = id,
                    FileName = FileName,
                    File = file,
                    FileType = (AttachmentTypes)fileTypeValue
                });

                return HandleResult(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while uploading the document: {ex.Message}");
            }
        }
    }
}
