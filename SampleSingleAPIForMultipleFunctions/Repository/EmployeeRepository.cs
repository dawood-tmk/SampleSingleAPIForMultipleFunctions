using Microsoft.EntityFrameworkCore;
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
        public Task<List<Employee>> GetEmployeesAsync(EmployeeFilterDto filter)
        {
            IQueryable<Employee> query = _context.Employees;

            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                query = query.Where(e => e.Name.Contains(filter.Name));
            }

            if (!string.IsNullOrWhiteSpace(filter.Email))
            {
                query = query.Where(e => e.Email.Contains(filter.Email));
            }

            if (!string.IsNullOrWhiteSpace(filter.Department))
            {
                query = query.Where(e => e.Department.Contains(filter.Department));
            }

            if (!string.IsNullOrWhiteSpace(filter.Designation))
            {
                query = query.Where(e => e.Designation.Contains(filter.Designation));
            }

            if (filter.IsActive.HasValue)
            {
                query = query.Where(e => e.IsActive == filter.IsActive.HasValue);
            }

            if (filter.MinSalary.HasValue)
            {
                query = query.Where(e => e.Salary <= filter.MinSalary);
            }

            if (filter.MaxSalary.HasValue)
            {
                query = query.Where(e => e.Salary >= filter.MaxSalary);
            }

            return query.ToListAsync();



        }
    }
}
