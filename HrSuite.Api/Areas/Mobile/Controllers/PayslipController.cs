using Application.Mobile.Payslip;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrSuite.Api.Areas.Mobile.Controllers
{
    public class PayslipController : BaseApiController
    {
        [AllowAnonymous]
        [HttpGet("id")]
        public async Task<IActionResult> GetPayslipById(int id)
        {
            return HandleResult(await Mediator.Send(new GetPayslip.Query { PayslipId = id }));
        }

        [AllowAnonymous]
        [HttpGet("payslips")]
        public async Task<IActionResult> ListPayslip()
        {
            return HandleResult(await Mediator.Send(new ListPayslips.Query { Id = UserId }));
        }
    }
}
