using Application.Core;
using Application.Portal.Organization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrSuite.Api.Areas.Portal.Controllers
{
    public class OrganizationController : BaseApiController
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetOrganization([FromQuery] PagingParams pagingParams, string? Keyword)
        {
            return HandlePagedResult(await Mediator.Send(new GetOrganization.Query { Params = pagingParams, Keyword = Keyword}));
        }

        [AllowAnonymous]
        [HttpGet("departments")]
        public async Task<IActionResult> GetDepartments()
        {
            return HandleResult(await Mediator.Send(new GetDepartments.Query { }));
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
            return HandleResult(await Mediator.Send(new GetEmployeeDetails.Query { Id = id }));
        }
    }
}
