using Mediator.Command;
using Mediator.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CustomMediator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TestController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("test")]
        public async Task<ActionResult<string>> Test([FromBody] TestCommandNoReturn command)
        {
            //var result = await _mediator.SendAsync(command);
            await _mediator.SendAsync(command);

            //return Ok(result);
            return Ok();
        }
    }
}
