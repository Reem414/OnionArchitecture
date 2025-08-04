using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace BL.Dto
{
    public class DepartmentDto
    {
        public int Id { get; set; }
        //[MaxLength(30)]
        public string Name { get; set; }
        //[MaxLength(50)]
        public string? Desc { get; set; }

        public DepartmentDto()
        {

        }
        public DepartmentDto(Department department)
        {
                 
            {
                Id = department.Id;
                Name = department.Name;
                Desc = department.Desc;
            };
        }


        public Department convertToModel(DepartmentDto Dto)
        {
            var department = new Department();
            {
                Id = Dto.Id;
                Name = Dto.Name;
                Desc = Dto.Desc;
                

            }
            return department;
        }
        public static DepartmentDto FromModel (Department department)
        {
            return new DepartmentDto()
            {
                Id = department.Id,
                Name = department.Name,
                Desc = department.Desc,
            };
        }
    }
}
