using Microsoft.AspNetCore.Mvc;

namespace WidgetsNet.Controllers
{
    [ApiController]
    [Route("v1/orders")]
    public class OrdersController : Controller
    {
        public OrdersController()
        {

        }

        [HttpGet]
        public async Task<IActionResult> GetOrders(CancellationToken ct)
        {
            return Ok();
        }

        [HttpGet("{orderId}", Name = "Get Order")]
        public async Task<IActionResult> GetOrder(Guid orderId, CancellationToken ct)
        {
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> AddOrder(Guid userId)
        {
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrder(Guid orderId)
        {
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteOrder(Guid orderId)
        {
            return Ok();
        }
    }
}
