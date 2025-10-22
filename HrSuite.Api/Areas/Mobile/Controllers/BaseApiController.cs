using Application.Core;
using HrSuite.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HrSuite.Api.Areas.Mobile.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area(areaName: "mobile")]
    public class BaseApiController : ControllerBase
    {
        private IMediator _mediator;

        public string UserId
        {
            get
            {
                if (User != null)
                {

                    var userIdNameClaim = User.Claims.FirstOrDefault(c => c.Type == "id");

                    if (userIdNameClaim != null)
                        return userIdNameClaim.Value;
                }

                return null;
            }
        }

        public string Role
        {
            get
            {
                if (User != null)
                {
                    var userRoleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);

                    if (userRoleClaim != null)
                        return userRoleClaim.Value;
                }

                return null;
            }
        }

        public string Email
        {
            get
            {
                if (User != null)
                {

                    var userEmailClaim = User.Claims.FirstOrDefault(c => c.Type == "email");

                    if (userEmailClaim != null)
                        return userEmailClaim.Value;
                }

                return null;
            }
        }
        public string ProfileId
        {
            get
            {
                if (User != null)
                {

                    var userProfileId = User.Claims.FirstOrDefault(c => c.Type == "profileId");

                    if (userProfileId != null)
                        return userProfileId.Value;
                }

                return null;
            }
        }

        protected IMediator Mediator => _mediator ??=
            HttpContext.RequestServices.GetService<IMediator>();

        protected ActionResult HandleResult<T>(Result<T> result)
        {
            if (!result.IsSuccess)
                return BadRequest(result.Error);

            if (result.Value == null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(result.SuccessMessage))
                return Ok(result);

            return Ok(new { Value = result.Value, SuccessMessage = result.SuccessMessage });
        }

        protected ActionResult HandlePagedResult<T>(Result<PagedList<T>> result)
        {
            if (result == null)
                return NotFound();

            if (result.IsSuccess && result.Value != null)
            {
                Response.AddPaginationHeader(result.Value.CurrentPage, result.Value.PageSize,
                    result.Value.TotalCount, result.Value.TotalPages);

                return Ok(result.Value);
            }

            if (result.IsSuccess && result.Value == null)
                return NotFound();

            return BadRequest(result.Error);
        }
    }
}
