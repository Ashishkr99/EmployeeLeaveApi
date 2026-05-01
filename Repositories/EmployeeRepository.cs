using EmployeeLeaveApi.Data;
using EmployeeLeaveApi.Models;

namespace EmployeeLeaveApi.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }
        public List<Employee> GetEmployees()
        {
            return _context.Employees.ToList();
        }

        public Employee CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);

            _context.SaveChanges();

            return employee;
        }

        public Employee? GetEmployeeById(int id)
        {
            return _context.Employees.FirstOrDefault(e => e.Id == id);
        }

        public Employee? UpdateEmployee(int id, Employee employee)
        {
            var existingEmployee = _context.Employees.FirstOrDefault(e => e.Id == id);

            if (existingEmployee == null)
            {
                return null;
            }

            existingEmployee.Name = employee.Name;
            existingEmployee.Department = employee.Department;

            _context.SaveChanges();

            return existingEmployee;
        }

        public bool DeleteEmployee(int id)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
            {
                return false;
            }

            _context.Employees.Remove(employee);

            _context.SaveChanges();

            return true;
        }


    }
}
