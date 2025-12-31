using SampleSingleAPIForMultipleFunctions.Contracts;
using SampleSingleAPIForMultipleFunctions.Entities;
using SampleSingleAPIForMultipleFunctions.Interface;

namespace SampleSingleAPIForMultipleFunctions.Repository
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        public Task<List<Employee>> GetEmployees(EmployeeFilterDto filter)
        {
            return _employeeRepository.GetEmployeesAsync(filter);
        }
    }
}
