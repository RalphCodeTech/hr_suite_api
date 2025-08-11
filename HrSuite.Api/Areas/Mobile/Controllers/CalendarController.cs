using Application.Mobile.Calendar;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrSuite.Api.Areas.Mobile.Controllers
{
    public class CalendarController : BaseApiController
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> FetchPublicHolidays()
        {
            return HandleResult(await Mediator.Send(new ListCalendarEvents.Query { Id = UserId}));
        }
    }
}
