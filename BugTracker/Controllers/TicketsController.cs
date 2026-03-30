using Infrastructure.Contracts.Tickets;
using Infrastructure.UseCases.Tickets;
using Microsoft.AspNetCore.Mvc;

namespace BugTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly CreateTicketUseCase _createTicketUseCase;

        public TicketsController(CreateTicketUseCase createTicketUseCase)
        {
            _createTicketUseCase = createTicketUseCase;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(CreateTicketResult), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTicket(
            [FromForm] CreateTicketCommand command,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _createTicketUseCase.Execute(command);

            return StatusCode(StatusCodes.Status201Created, result);
        }

        //[HttpGet("{id:guid}")]
        //[ProducesResponseType(typeof(CreateTicketResult), StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public async Task<IActionResult> GetById([FromRoute] Guid id)
        //{
        //    // placeholder — wire up GetTicketByIdUseCase later
        //    return NotFound();
        //}
    }
}
