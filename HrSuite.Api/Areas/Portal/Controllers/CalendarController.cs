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
        [HttpGet("holidays")]
        public async Task<IActionResult> GetHolidays()
        {
            return HandleResult(await Mediator.Send(new GetPublicHolidays.Query { }));
        }

        [AllowAnonymous]
        [HttpPost("holidays")]
        public async Task<IActionResult> CreatePublicHoliday(CalendarDto PublicHolidayDto)
        {
            return HandleResult(await Mediator.Send(new CreatePublicHoliday.Command { PublicHoliday = PublicHolidayDto }));
        }
        [AllowAnonymous]
        [HttpPut("holidays")]
        public async Task<IActionResult> UpdatePublicHoliday(CalendarDto PublicHolidayDto)
        {
            return HandleResult(await Mediator.Send(new UpdatePublicHoliday.Command { PublicHoliday = PublicHolidayDto }));
        }
        [AllowAnonymous]
        [HttpDelete("holidays/{id}")]
        public async Task<IActionResult> DeletePublicHoliday(int id)
        {
            return HandleResult(await Mediator.Send(new DeletePublicHoliday.Command { Id = id }));
        }
    }
}
