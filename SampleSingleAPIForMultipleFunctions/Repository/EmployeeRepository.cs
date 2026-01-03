using Microsoft.EntityFrameworkCore;
using SampleSingleAPIForMultipleFunctions.Common.Extensions;
using SampleSingleAPIForMultipleFunctions.Contracts;
using SampleSingleAPIForMultipleFunctions.Data;
using SampleSingleAPIForMultipleFunctions.Entities;
using SampleSingleAPIForMultipleFunctions.Interface;

namespace SampleSingleAPIForMultipleFunctions.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Employee>> GetEmployeesAsync(EmployeeFilterDto filter)
        {
            IQueryable<Employee> query = _context.Employees;

            query = query
                .WhereInIgnoreCase(
                    filter.Id.ToFilterList(),
                    e => e.Id.ToString());

            query = query
                .WhereInIgnoreCase(
                    filter.EmployeeCodes.ToFilterList(),
                    e => e.EmployeeCode)

                .WhereInIgnoreCase(
                    filter.Names.ToFilterList(),
                    e => e.Name)

                .WhereInIgnoreCase(
                    filter.Departments.ToFilterList(),
                    e => e.Department)

                .WhereInIgnoreCase(
                    filter.Designations.ToFilterList(),
                    e => e.Designation)

                .WhereInIgnoreCase(
                    filter.Emails.ToFilterList(),
                    e => e.Email);

            if (filter.IsActive.HasValue)
                query = query.Where(e => e.IsActive == filter.IsActive.Value);

            if (filter.MinSalary.HasValue)
                query = query.Where(e => e.Salary >= filter.MinSalary.Value);

            if (filter.MaxSalary.HasValue)
                query = query.Where(e => e.Salary <= filter.MaxSalary.Value);

            return await query.ToListAsync();
        }


    }
}
