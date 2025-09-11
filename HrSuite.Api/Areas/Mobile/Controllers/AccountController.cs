using Application.DTOs;
using Application.Mobile.Accounts;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HrSuite.Api.Areas.Mobile.Controllers
{
    public class AccountController : BaseApiController
    {

        [AllowAnonymous]
        [HttpPost("signin")]
        public async Task<IActionResult> SignIn(SignInDto signInDto)
        {
            return HandleResult(await Mediator.Send(new SignIn.Command { SignInDto = signInDto }));
        }

        [AllowAnonymous]
        [HttpGet("user")]
        public async Task<IActionResult> User()
        {
            return HandleResult(await Mediator.Send(new GetUserBalances.Query { Id = UserId }));
        }

    }
}
