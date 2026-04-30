using Microsoft.AspNetCore.Mvc;
using TaskApp.Service;

namespace TaskApplicationWebAPI.Controllers
{
    [ApiController]
    [Route("task/[controller]")]
    public class TaskController : ControllerBase
    {
        public TaskService inTaskService;// = new TaskService();

        public TaskController(TaskService _taskService)
        {
            inTaskService = _taskService;
        }

        [HttpGet(Name = "GetTenTask")]
        public IActionResult GetTaskList()
        {
            return Ok(inTaskService.GetTasksInPage(11, 20));
        }
    }
}
