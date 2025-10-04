namespace Application.DTOs.Reports
{
    public class HeadcountReportDto
    {
        public int TotalEmployees { get; set; }
        public List<DepartmentHeadcountDto> ByDepartment { get; set; }
    }

    public class DepartmentHeadcountDto
    {
        public string Department { get; set; }
        public int EmployeeCount { get; set; }
        public double Percentage { get; set; }
    }
}
