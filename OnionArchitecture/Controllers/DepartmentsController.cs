using BL.Dto;
using BL.Service;
using BL.Service.DepartmentService;
using DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OnionArchitecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {private readonly IDepartmentService _departmentService;
        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {
           
            return Ok(_departmentService.GetAll);
        }
        [HttpGet]
        [Route("GetById")]
        public IActionResult GetById(int id)
        {
            return Ok(_departmentService.getById(id));
        }

        [HttpPost]
        [Route("Add")]
        public IActionResult Add(DepartmentDto model)
        {
            return Ok(_departmentService.Add(model));
        }

        [HttpPut]
        [Route(nameof(Update))]
        public IActionResult Update(DepartmentDto model)
        {
            return Ok(_departmentService.Update(model));
        }

        [HttpDelete]
        [Route (nameof(Delete))]
        public IActionResult Delete(int id)
        {
            return Ok(_departmentService.Delete(id));
        }
       
    }
}
