using Application.DTOs;
using Application.Mobile.Accounts;
using Application.Mobile.Attachments;
using Application.Portal.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using GetAccountDetails = Application.Portal.Accounts.GetAccountDetails;
using GetUserBalances = Application.Portal.Accounts.GetUserBalances;
using ResetPassword = Application.Portal.Accounts.ResetPassword;
using SignIn = Application.Portal.Accounts.SignIn;

namespace HrSuite.Api.Areas.Portal.Controllers
{
    public class AccountController : BaseApiController
    {
        private readonly DataContext _context;

        public AccountController(DataContext dataContext)
        {
            _context = dataContext;
        }

        [AllowAnonymous]
        [HttpPost("create")]
        public async Task<IActionResult> Create(RegisterDto dto)
        {
            return HandleResult(await Mediator.Send(new CreateAccount.Command { NewUser = dto }));
        }

        [AllowAnonymous]
        [HttpPost("signin")]
        public async Task<IActionResult> SignIn(SignInDto signInDto)
        {
            return HandleResult(await Mediator.Send(new SignIn.Command { SignInDto = signInDto }));
        }

        [AllowAnonymous]
        [HttpGet("user")]
        public async Task<IActionResult> UserBalances()
        {
            return HandleResult(await Mediator.Send(new GetUserBalances.Query { Id = UserId }));
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Account()
        {
            return HandleResult(await Mediator.Send(new GetAccountDetails.Query { Id = UserId }));
        }


        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPasswordWithOtp(ResetPasswordDto request)
        {
            return HandleResult(await Mediator.Send(new ResetPassword.Command { RequestDto = request }));
        }

        [AllowAnonymous]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateAccount([FromBody] UpdateAccountDto dto)
        {
            return HandleResult(await Mediator.Send(new UpdateAccount.Command
            {
                UserId = UserId,
                UpdateDto = dto
            }));
        }

        [AllowAnonymous]
        [HttpPost("update-profile-image")]
        public async Task<IActionResult> UpdateProfileImage()
        {
            try
            {
                var form = await Request.ReadFormAsync();
                var file = form.Files?.FirstOrDefault(f => f.Name == "image");

                if (file == null || file.Length == 0)
                    return BadRequest("The image field is required.");

                // Validate file size (e.g., max 5MB)
                if (file.Length > 5 * 1024 * 1024)
                    return BadRequest("File size cannot exceed 5MB.");

                int profileId = await _context.Profiles.Where(x => x.AppUserId == UserId).Select(x => x.Id).FirstOrDefaultAsync();
                int attachmentId = await _context.RecordsAttachments.Where(x => x.RecordId == profileId && x.AttachmentTypeId == "Profile").Select(x => x.Id).FirstOrDefaultAsync();

                var fileDto = new FileDto
                {
                    Id = attachmentId, // New file
                    FileUrl = "",
                    AttachmentType = "Profile",
                    RecordId = profileId,
                    RecordTypeId = 0,
                };

                var result = await Mediator.Send(new AddOrUpdateRecordAttachments.Command
                {
                    FileDto = fileDto,
                    FormFile = new List<IFormFile> { file }
                });

                return HandleResult(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while updating the profile image.");
            }
        }
    }
}
