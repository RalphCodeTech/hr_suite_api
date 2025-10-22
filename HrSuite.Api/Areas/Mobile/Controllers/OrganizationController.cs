using Application.DTOs;
using Application.Mobile.Accounts;
using Application.Mobile.Organization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrSuite.Api.Areas.Mobile.Controllers
{
    public class OrganizationController : BaseApiController
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetOrganization()
        {
            return HandleResult(await Mediator.Send(new GetOrganization.Query { }));
        }

        // [Authorize(Roles = "Admin")]
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> AccountById(int id)
        {
            return HandleResult(await Mediator.Send(new GetEmployeeDetails.Query { Id = id }));
        }

        [AllowAnonymous]
        [HttpGet("{id}/documents")]
        public async Task<IActionResult> GetEmployeeDocuments(int id)
        {
            return HandleResult(await Mediator.Send(new GetEmployeeDocuments.Query { Id = id, RequestorId = int.Parse(ProfileId), Role = Role }));
        }
    }
}
