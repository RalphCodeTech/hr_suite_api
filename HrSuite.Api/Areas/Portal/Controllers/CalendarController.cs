using Application.DTOs;
using Application.Mobile.Accounts;
using Application.Mobile.Calendar;
using Application.Portal.Calendar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrSuite.Api.Areas.Portal.Controllers
{
    public class CalendarController : BaseApiController
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetCalendarEvents()
        {
            return HandleResult(await Mediator.Send(new ListCalendarEvents.Query { Id = UserId }));
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> UpsertPublicHolidays(CalendarDto PublicHolidayDto)
        {
            return HandleResult(await Mediator.Send(new UpsertPublicHoliday.Command { PublicHoliday = PublicHolidayDto }));
        }
    }
}
