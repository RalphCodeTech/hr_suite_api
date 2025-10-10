using Application.Portal.Payslip;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrSuite.Api.Areas.Portal.Controllers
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

        [AllowAnonymous]
        [HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadPayslipPdf(int id)
        {
            var result = await Mediator.Send(new GeneratePayslipPdf.Query { PayslipId = id });

            if (!result.IsSuccess)
            {
                return BadRequest(result.Error);
            }

            // Return PDF file
            return File(result.Value, "application/pdf", $"Payslip_{id}.pdf");
        }
    }
}
