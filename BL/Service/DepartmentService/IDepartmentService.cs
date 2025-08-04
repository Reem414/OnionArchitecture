using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL.Dto;

namespace BL.Service.DepartmentService
{
    public interface IDepartmentService
    {
        List<DepartmentDto> GetAll();
        DepartmentDto getById(int id);
        DepartmentDto Add(DepartmentDto dto);
        DepartmentDto Update(DepartmentDto dto);
        bool Delete(int id);
    }
}
