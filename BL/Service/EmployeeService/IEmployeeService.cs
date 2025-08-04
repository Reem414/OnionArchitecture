using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL.Dto;

namespace BL.Service.EmployeeService
{
    public interface IEmployeeService
    {
        List<EmployeeDto> GetAll();
    }
}
