namespace EmployeeLeaveApi.Models
{
    public class Employee
    {
        public int Id { get; set; } // Primary key, unique id for employee

        public string Name { get; set; } = ""; // Employee name

        public string Department { get; set; } = ""; // Employee department
    }
}
