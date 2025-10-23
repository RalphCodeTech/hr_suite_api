using Application.Mobile.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrSuite.Api.Areas.Portal.Controllers
{
    public class ReportsController : BaseApiController
    {
        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("headcount")]
        public async Task<IActionResult> GetHeadcount([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            return HandleResult(await Mediator.Send(new GetHeadcount.Query { StartDate = startDate, EndDate = endDate }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("department-health")]
        public async Task<IActionResult> GetDepartmentHealth([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            return HandleResult(await Mediator.Send(new GetDepartmentHealth.Query { StartDate = startDate, EndDate = endDate }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("leave-balance-summary")]
        public async Task<IActionResult> GetLeaveBalanceSummary()
        {
            return HandleResult(await Mediator.Send(new GetLeaveBalanceSummary.Query { }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("pending-leave-requests")]
        public async Task<IActionResult> GetPendingLeaveRequests()
        {
            return HandleResult(await Mediator.Send(new GetPendingLeaveRequests.Query { }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("leave-approval-rate")]
        public async Task<IActionResult> GetLeaveApprovalRate()
        {
            return HandleResult(await Mediator.Send(new GetLeaveApprovalRate.Query { }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("total-payroll-cost")]
        public async Task<IActionResult> GetTotalPayrollCost([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            return HandleResult(await Mediator.Send(new GetTotalPayrollCost.Query { StartDate = startDate, EndDate = endDate }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("salary-distribution")]
        public async Task<IActionResult> GetSalaryDistribution()
        {
            return HandleResult(await Mediator.Send(new GetSalaryDistribution.Query { }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("request-processing-time")]
        public async Task<IActionResult> GetRequestProcessingTime([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            return HandleResult(await Mediator.Send(new GetRequestProcessingTime.Query { StartDate = startDate, EndDate = endDate }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("pending-requests-dashboard")]
        public async Task<IActionResult> GetPendingRequestsDashboard()
        {
            return HandleResult(await Mediator.Send(new GetPendingRequestsDashboard.Query { }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("approval-bottlenecks")]
        public async Task<IActionResult> GetApprovalBottlenecks()
        {
            return HandleResult(await Mediator.Send(new GetApprovalBottlenecks.Query { }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("request-type-breakdown")]
        public async Task<IActionResult> GetRequestTypeBreakdown([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            return HandleResult(await Mediator.Send(new GetRequestTypeBreakdown.Query { StartDate = startDate, EndDate = endDate }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("manager-performance")]
        public async Task<IActionResult> GetManagerPerformance([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            return HandleResult(await Mediator.Send(new GetManagerPerformance.Query { StartDate = startDate, EndDate = endDate }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("hr-workload")]
        public async Task<IActionResult> GetHRWorkload([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            return HandleResult(await Mediator.Send(new GetHRWorkload.Query { StartDate = startDate, EndDate = endDate }));
        }

        [Authorize(Roles = "Admin,CEO")]
        [HttpGet("executive-dashboard")]
        public async Task<IActionResult> GetExecutiveDashboard()
        {
            return HandleResult(await Mediator.Send(new GetExecutiveDashboard.Query { }));
        }
    }
}
