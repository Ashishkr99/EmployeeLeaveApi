using EmployeeLeaveApi.Models;

namespace EmployeeLeaveApi.Repositories
{
    public interface IEmployeeRepository
    {
        List<Employee> GetEmployees();

        Employee CreateEmployee(Employee employee);

        Employee? GetEmployeeById(int id);

        Employee? UpdateEmployee(int id, Employee employee);

        bool DeleteEmployee(int id);
    }
}
