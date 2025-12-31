namespace SampleSingleAPIForMultipleFunctions.Contracts
{
    public class EmployeeFilterDto
    {
        public string? EmployeeCode { get; set; }
        public string? Name { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? Email { get; set; }
        public bool? IsActive { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
    }
}
