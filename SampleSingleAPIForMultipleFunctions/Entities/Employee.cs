namespace SampleSingleAPIForMultipleFunctions.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; } = null!;
        public string Name { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string Email { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
    }
}
