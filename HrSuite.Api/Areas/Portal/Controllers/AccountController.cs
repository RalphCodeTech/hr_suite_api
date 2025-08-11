using Application.DTOs;
using Application.Portal.Accounts;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HrSuite.Api.Areas.Portal.Controllers
{
    public class AccountController : BaseApiController
    {

        [AllowAnonymous]
        [HttpPost("create")]
        public async Task<IActionResult> Create(RegisterDto dto)
        {
            return HandleResult(await Mediator.Send(new CreateAccount.Command { NewUser = dto }));
        }


    }
}
