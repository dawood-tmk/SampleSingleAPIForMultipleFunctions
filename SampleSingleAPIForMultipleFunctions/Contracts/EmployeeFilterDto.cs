namespace SampleSingleAPIForMultipleFunctions.Contracts
{
    public class EmployeeFilterDto
    {
        public string? Id { get; set; }
        public string? EmployeeCodes { get; set; }
        public string? Names { get; set; }
        public string? Departments { get; set; }
        public string? Designations { get; set; }
        public string? Emails { get; set; }

        public bool? IsActive { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
    }
}
