using Application.Core;
using Application.DTOs;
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
            return HandleResult(await Mediator.Send(new GetEmployeeDetails.Query { Id = id }));
        }
    }
}
