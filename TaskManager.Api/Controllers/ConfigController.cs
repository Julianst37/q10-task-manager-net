using Microsoft.AspNetCore.Mvc;
using Q10.TaskManager.Infrastructure.Interfaces;
using Q10.TaskManager.Infrastructure.Repositories;

namespace TaskManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        public IConfig _config {  get; set; }

        public ConfigController(IEnumerable<IConfig> configs) 
        {
            _config = configs.OfType<EnvironmentRepository>().FirstOrDefault();
        
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_config.GetValue("EASPNETCORE_ENVIRONMENT"));
        }
    }
}
