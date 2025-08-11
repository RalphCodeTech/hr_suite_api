using Application.DTOs;
using Application.Mobile.Accounts;
using Application.Portal.Calendar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrSuite.Api.Areas.Portal.Controllers
{
    public class CalendarController : BaseApiController
    {
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> UpsertPublicHolidays(CalendarDto PublicHolidayDto)
        {
            return HandleResult(await Mediator.Send(new UpsertPublicHoliday.Command { PublicHoliday = PublicHolidayDto }));
        }
    }
}
