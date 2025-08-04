using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BL.Dto;
using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace BL.Service.DepartmentService
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ApplicationDbContext _context;

        public DepartmentService(ApplicationDbContext context)
        {
            _context = context;
        }

      

        public List<DepartmentDto> GetAll()
        {
       
            var data = _context.Departments
            .Select(d=>new DepartmentDto(d))
            .ToList();
            return data ?? new List<DepartmentDto>();
        }
        

       

        public DepartmentDto getById(int id)
        {
         
            return _context.Departments
                .Where(d => d.Id == id)
                .Select(d => new DepartmentDto(d))
                .FirstOrDefault() ?? new DepartmentDto();
           
        }

        public DepartmentDto Add(DepartmentDto dto)
        {
            var department = dto.convertToModel(dto);
            try
            {
             
                if (!string.IsNullOrWhiteSpace(dto.Name))
                {
                    _context.Departments.Add(department);
                    _context.SaveChanges();
                }
               
            }
            catch (IndexOutOfRangeException e)
            {
                throw new ArgumentOutOfRangeException( "cant added this department.", e);
            }
            return new DepartmentDto(department);
        }

        public DepartmentDto Update(DepartmentDto dto)
        {
           var oldDepartment = _context.Departments .FirstOrDefault(d => d.Id == dto.Id);
            if (oldDepartment == null)
            {
                try
                {
                    oldDepartment.Desc = dto.Desc;
                    oldDepartment.Name = dto.Name;
                    _context.Departments.Update(oldDepartment);
                    _context.SaveChanges();
                }
                catch (Exception e)
                {
                    throw new ArgumentOutOfRangeException($"cant added this department Name{dto.Name}.", e);
                }
            }
            return new DepartmentDto(oldDepartment);
        }

        public bool Delete(int id)
        {
            var IsDeleted = false;
            var department = _context.Departments.FirstOrDefault(de => de.Id == id);
            if(department == null)
            {
                _context.Remove(department);
                _context.SaveChanges();
            }
            return IsDeleted;
            
        }
    }
    
}
