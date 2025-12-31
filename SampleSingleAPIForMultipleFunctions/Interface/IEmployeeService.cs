using SampleSingleAPIForMultipleFunctions.Contracts;
using SampleSingleAPIForMultipleFunctions.Entities;

namespace SampleSingleAPIForMultipleFunctions.Interface
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetEmployees(EmployeeFilterDto filter);
    }
}
