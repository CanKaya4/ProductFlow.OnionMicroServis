using Log.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Log.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private readonly ILogRepository _logRepository;

        public LogsController(ILogRepository logRepository)
        {
            _logRepository = logRepository;
        }
        [HttpGet("products")]
        public async Task<IActionResult> GetProductLogs()
        {
            var logs = await _logRepository.GetProductLogsAsync();
            return Ok(logs);
        }
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategoryLogs()
        {
            var logs = await _logRepository.GetCategoryLogsAsync();
            return Ok(logs);
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllLogs()
        {
            var pLogs = await _logRepository.GetProductLogsAsync();
            var cLogs = await _logRepository.GetCategoryLogsAsync();

            return Ok(new { ProductLogs = pLogs, CategoryLogs = cLogs });
        }
    }
}
