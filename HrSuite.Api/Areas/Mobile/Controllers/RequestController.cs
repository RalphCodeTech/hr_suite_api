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

                var RequestDto = JsonConvert.DeserializeObject<CreateRequestDto>(requestDtoJson);

                if (RequestDto == null)
                    return BadRequest("Invalid request data format.");

                FileDto? imageDto = null;
                IFormFile? file = null;

                if (RequestDto.RequestTypeId == (int)SD.RequestTypes.Sick)
                {
                    file = form.Files?.FirstOrDefault();
                    var imageDtoJson = form["requestDto"];

                    if (!string.IsNullOrWhiteSpace(imageDtoJson))
                    {
                        imageDto = JsonConvert.DeserializeObject<FileDto>(imageDtoJson);
                    }
                }

                var result = await Mediator.Send(new UpsertRequest.Command { requestDto = RequestDto });

                if (!result.IsSuccess || result?.Value == null)
                {
                    return BadRequest("Couldn't create request");
                }

                if (RequestDto.RequestTypeId == (int)SD.RequestTypes.Sick && imageDto != null && file != null)
                {
                    imageDto.RecordId = result.Value;
                    return HandleResult(await Mediator.Send(new AddOrUpdateRecordAttachments.Command
                    {
                        FileDto = imageDto,
                        FormFile = new List<IFormFile> { file }
                    }));
                }

                return Ok(new { RequestId = result.Value, Message = "Request created successfully" });
            }
            catch (JsonException ex)
            {
                return BadRequest($"Invalid JSON format: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Log the exception here
                return StatusCode(500, "An error occurred while processing the request");
            }
        }

        [AllowAnonymous]
        [HttpGet("wfhentity")]
        public async Task<IActionResult> GetAllowedWFH()
        {
            return HandleResult(await Mediator.Send(new GetCorporateWFH.Query { }));
        }

        [AllowAnonymous]
        [HttpGet("update")]
        public async Task<IActionResult> GetAllowedWFH(UpdateRequestDto requestDto)
        {
            return HandleResult(await Mediator.Send(new UpdateRequest.Command { RequestDto = requestDto, UserId = UserId }));
        }
    }
}
