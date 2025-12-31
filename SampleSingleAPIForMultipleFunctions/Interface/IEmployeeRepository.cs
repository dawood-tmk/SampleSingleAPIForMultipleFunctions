using SampleSingleAPIForMultipleFunctions.Contracts;
using SampleSingleAPIForMultipleFunctions.Entities;

namespace SampleSingleAPIForMultipleFunctions.Interface
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetEmployeesAsync(EmployeeFilterDto filter);
    }
}
