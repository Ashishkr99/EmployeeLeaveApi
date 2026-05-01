using EmployeeLeaveApi.DTOs;
using EmployeeLeaveApi.Models;
namespace EmployeeLeaveApi.Services
{
    public interface IEmployeeService
    {
        List<Employee> GetEmployees();

        Employee CreateEmployee(EmployeeDto employeeDto);

        Employee? GetEmployeeById(int id);

        Employee? UpdateEmployee(int id, EmployeeDto employeeDto);

        bool DeleteEmployee(int id);
    }
}
