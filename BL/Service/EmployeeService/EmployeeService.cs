using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL.Dto;
using DAL.Data;

namespace BL.Service.EmployeeService
{
    public class EmployeeService : IEmployeeService
    {
        private readonly  ApplicationDbContext _contect;
        public EmployeeService(ApplicationDbContext contect)
        {
            _contect = contect;
        }
        public List<EmployeeDto> GetAll()
        {
                var data = _contect.Employees
                .Select(e=>new EmployeeDto(e))
                .ToList();
            return data ?? new List<EmployeeDto>();
        }


    }
}
