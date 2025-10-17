using Application.DTOs;
using Application.Mobile.Attachments;
using Application.Mobile.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Utilities;

namespace HrSuite.Api.Areas.Mobile.Controllers
{
    public class RequestController : BaseApiController
    {
        [AllowAnonymous]
        [HttpGet("myrequests")]
        public async Task<IActionResult> GetUserRequests()
        {
            return HandleResult(await Mediator.Send(new GetMyRequests.Query { Id = UserId }));
        }

        [AllowAnonymous]
        [HttpGet("teamrequests")]
        public async Task<IActionResult> GetTeamRequests()
        {
            return HandleResult(await Mediator.Send(new GetTeamRequests.Query { Id = UserId, Role = Role}));
        }

        [AllowAnonymous]
        [HttpGet("id")]
        public async Task<IActionResult> GetRequestById(int id)
        {
            return HandleResult(await Mediator.Send(new GetRequestById.Query { Id = id }));
        }

        [AllowAnonymous]
        [HttpGet("leaves")]
        public async Task<IActionResult> GetUserLeaves(int id)
        {
            return HandleResult(await Mediator.Send(new GetUserLeaves.Query { Id = id }));
        }

        [HttpGet("wfh")]
        public async Task<IActionResult> GetUserWFH(int id)
        {
            return HandleResult(await Mediator.Send(new GetUserWFH.Query { Id = id }));
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateRequest(UpdateRequestDto dto)
        {
            return HandleResult(await Mediator.Send(new UpdateRequest.Command { RequestDto = dto, UserId = UserId, Role = Role }));
        }

        [AllowAnonymous]
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitRequest()
        {
            try
            {
                var form = await Request.ReadFormAsync();
                var requestDtoJson = form["requestDto"];

                if (string.IsNullOrWhiteSpace(requestDtoJson))
                    return BadRequest("Request data is missing.");

                var requestDto = JsonConvert.DeserializeObject<CreateRequestDto>(requestDtoJson);

                if (requestDto == null)
                    return BadRequest("Invalid request data format.");

                IFormFile? file = form.Files?.FirstOrDefault();
                FileDto? fileDto = null;

                if (file != null)
                {
                    var fileDtoJson = form["file"];
                    if (!string.IsNullOrWhiteSpace(fileDtoJson))
                    {
                        fileDto = JsonConvert.DeserializeObject<FileDto>(fileDtoJson);
                    }
                    else
                    {
                        fileDto = new FileDto();
                    }
                }

                var result = await Mediator.Send(new CreateRequest.Command { requestDto = requestDto });

                if (!result.IsSuccess || result?.Value == null)
                    return BadRequest("Couldn't create request");

                if (file != null && fileDto != null)
                {
                    fileDto.RecordId = result.Value;
                    var attachmentResult = await Mediator.Send(new AddOrUpdateRecordAttachments.Command
                    {
                        FileDto = fileDto,
                        FormFile = new List<IFormFile> { file }
                    });
                    return HandleResult(attachmentResult);
                }

                return Ok(new { RequestId = result.Value, Message = "Request created successfully" });
            }
            catch (JsonException ex)
            {
                return BadRequest($"Invalid JSON format: {ex.Message}");
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while processing the request");
            }
        }


        [AllowAnonymous]
        [HttpGet("wfhentity")]
        public async Task<IActionResult> GetAllowedWFH()
        {
            return HandleResult(await Mediator.Send(new GetCorporateWFH.Query { }));
        }
    }
}
