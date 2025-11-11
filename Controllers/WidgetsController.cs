using Microsoft.AspNetCore.Mvc;

namespace WidgetsNet.Controllers
{
    [ApiController]
    [Route("v1/widgets")]
    public class WidgetsController : Controller
    {
        public WidgetsController()
        {

        }

        [HttpGet]
        public async Task<IActionResult> GetWidgets(CancellationToken ct)
        {
            return Ok();
        }

        [HttpGet("{widgetId}", Name = "Get Widget")]
        public async Task<IActionResult> GetWidget(Guid widgetId, CancellationToken ct)
        {
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> AddWidget(Guid widgetId)
        {
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateWidget(Guid widgetId)
        {
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteWidget(Guid widgetId)
        {
            return Ok();
        }
    }
}
