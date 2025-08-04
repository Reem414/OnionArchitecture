using BL.Service.TaskService;
using Microsoft.AspNetCore.Mvc;

namespace OnionArchitecture.Controllers
{
    public class TasksController : Controller
    { private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {
            
            return Ok(_taskService.GetAll());
        }
    }
}
