namespace Application.DTOs.Reports
{
    public class ExecutiveDashboardDto
    {
        // Headcount
        public int TotalHeadcount { get; set; }
        public int MonthOverMonthHeadcountChange { get; set; }

        // Payroll
        public double TotalPayrollUSD { get; set; }
        public double TotalPayrollLBP { get; set; }
        public double MonthOverMonthPayrollChange { get; set; }

        // Pending Requests
        public int TotalPendingRequests { get; set; }
        public int UrgentRequests { get; set; }

        // Leave Balance Health
        public double AverageLeaveBalance { get; set; }
        public int EmployeesWithLowBalance { get; set; }
        public string LeaveBalanceHealth { get; set; } // "Healthy", "Warning", "Critical"

        // Additional KPIs
        public double ApprovalRate { get; set; }
        public double AverageProcessingTime { get; set; }
        public int DepartmentCount { get; set; }

        // Alerts
        public List<AlertDto> Alerts { get; set; }
    }

    public class AlertDto
    {
        public string Type { get; set; } // "HighTurnover", "LowLeaveBalance", "DelayedApprovals"
        public string Message { get; set; }
        public string Severity { get; set; } // "Low", "Medium", "High"
    }
}
