using Microsoft.AspNetCore.Mvc;
using SampleSingleAPIForMultipleFunctions.Contracts;
using SampleSingleAPIForMultipleFunctions.Interface;

namespace SampleSingleAPIForMultipleFunctions.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet("employee")]
        public async Task<IActionResult> GetEmployee([FromQuery] EmployeeFilterDto filter)
        {
            var employeelist = await _employeeService.GetEmployees(filter);
            return Ok(employeelist);
        }

    }
}
