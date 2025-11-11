using Microsoft.AspNetCore.Mvc;

namespace WidgetsNet.Controllers
{
    [ApiController]
    [Route("v1/users")]
    public class UsersController : Controller
    {
        public UsersController()
        {

        }

        [HttpGet]
        public async Task<IActionResult> GetUsers(CancellationToken ct)
        {
            return Ok();
        }

        [HttpGet("{userId}", Name = "Get User")]
        public async Task<IActionResult> GetUser(Guid userId, CancellationToken ct)
        {
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> AddUser(Guid userId)
        {
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUser(Guid userId)
        {
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteUser(Guid userId)
        {
            return Ok();
        }
    }
}
