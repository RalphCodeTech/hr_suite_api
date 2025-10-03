using Application.DTOs;
using Application.Mobile.Attachments;
using Application.Mobile.Feed;
using Application.Mobile.Payslip;
using Application.Mobile.Requests;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Persistence;
using Utilities;

namespace HrSuite.Api.Areas.Mobile.Controllers
{
    public class FeedController : BaseApiController
    {
        private readonly DataContext _context;
        public FeedController(DataContext dataContext)
        {
            _context = dataContext;    
        }

        [AllowAnonymous]
        [HttpGet("feed")]
        public async Task<IActionResult> GetFeed(int tens)
        {
            return HandleResult(await Mediator.Send(new GetFeed.Query { Tens = tens }));
        }

        [AllowAnonymous]
        [HttpPost("delete")]
        public async Task<IActionResult> DeletePost(int id)
        {
            return HandleResult(await Mediator.Send(new DeletePost.Command { Id = id }));
        }


        [AllowAnonymous]
        [HttpPost("create")]
        public async Task<IActionResult> CreateFeedPost()
        {
            try
            {
                var form = await Request.ReadFormAsync();
                var postDtoJson = form["postDto"];

                if (string.IsNullOrWhiteSpace(postDtoJson))
                    return BadRequest("Post data is missing.");

                var postDto = JsonConvert.DeserializeObject<CreateFeedPostDto>(postDtoJson);

                if (postDto == null)
                    return BadRequest("Invalid post data format.");

                if (form.Files.Count > 5)
                    return BadRequest("Maximum 5 media files allowed.");

                var feedPost = new Feed
                {
                    ProfileId = _context.Profiles.Where(x => x.AppUserId == UserId).Select(x => x.Id).FirstOrDefault(),
                    Text = postDto.Text,
                };

                var newFeed = _context.Feeds.Add(feedPost);
                await _context.SaveChangesAsync();

                if (form.Files.Count > 0)
                {
                    List<IFormFile> mediaFiles = new List<IFormFile>();

                    for (int i = 0; i < form.Files.Count; i++)
                    {
                        var file = form.Files.FirstOrDefault(f => f.Name == $"file{i}");
                        if (file != null)
                        {
                            // Validate file type
                            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".mp4", ".mov", ".avi", ".mkv", ".webm" };
                            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                            if (!allowedExtensions.Contains(fileExtension))
                                return BadRequest($"File type {fileExtension} is not allowed.");

                            if (file.Length > 10 * 1024 * 1024)
                                return BadRequest($"File {file.FileName} exceeds maximum size of 10MB.");

                            mediaFiles.Add(file);
                        }
                    }

                    if (mediaFiles.Count > 0)
                    {
                        var fileDto = new FileDto
                        {
                            Id = 0,
                            FileUrl = "",
                            AttachmentType = "Feed",
                            RecordId = newFeed.Entity.Id,
                            RecordTypeId = 0
                        };

                        return HandleResult(await Mediator.Send(new AddOrUpdateRecordAttachments.Command
                        {
                            FileDto = fileDto,
                            FormFile = mediaFiles
                        }));
                    }
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while creating the post.");
            }
        }
    }
}
