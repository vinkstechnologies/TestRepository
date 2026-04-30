using Microsoft.AspNetCore.Mvc;
using TaskApp.Service;

namespace TaskApplicationWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];
        public TaskService inTaskService;
       public WeatherForecastController(TaskService _taskService)
        {
            inTaskService = _taskService;

        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IActionResult Get()
        {
            return Ok(inTaskService.GetTasksInPage(0, 10));

        }
    }
}
