using Board.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Board.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BoardController : ControllerBase
    {
        public BoardController(BoardContext boardContext) { }

        [HttpGet]
        public async Task<ActionResult> Get()
        {

            return Ok();
        }
    }
}
