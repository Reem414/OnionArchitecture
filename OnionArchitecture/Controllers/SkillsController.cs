using BL.Service.SkillService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OnionArchitecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkillsController : ControllerBase
    {
        private readonly ISkillService _skillService;

        public SkillsController(ISkillService skillService)
        {
            _skillService = skillService;
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {
           
            return Ok(_skillService.GetAll());
        }
    }
}
