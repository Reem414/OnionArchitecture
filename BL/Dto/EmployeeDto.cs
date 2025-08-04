using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace BL.Dto
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SSN { get; set; }
        public int DepartmentId { get; set; }
        public List<int> TaskIds { get; set; }
        public EmployeeDto()
        {


        }
        public EmployeeDto(Employee employee)
        {
            Id = employee.Id;
            Name = employee.Name;
            SSN = employee.SSN;
            DepartmentId = employee.DepartmentId;
        }
        public Employee convertToModel(EmployeeDto Dto)
        {
            var Employee = new Employee();
            {
                Id = Dto.Id;
                Name = Dto.Name;
                SSN = Dto.SSN;
                DepartmentId = Dto.DepartmentId;

            }
            ;
            return Employee;
        }
        public static EmployeeDto FromModel(Employee employee)
        {
            return new EmployeeDto()
            {
                Id = employee.Id,
                Name = employee.Name,
                SSN = employee.SSN,
            };
        }
    }
}
