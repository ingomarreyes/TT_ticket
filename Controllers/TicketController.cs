using Microsoft.AspNetCore.Mvc;
using TT_ticket.Interfaces;
using TT_ticket.Models;

namespace TT_ticket.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _ticketService;


        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpGet]
        public IActionResult GetTickets()
        {
            var tickets = _ticketService.GetTickets();
            return Ok(tickets);
        }

        [HttpGet("{id}")]
        public IActionResult GetTicket(int id)
        {
            var ticket = _ticketService.GetTicketById(id);
            if (ticket == null) return NotFound();
            return Ok(ticket);
        }

        [HttpPost]
        public IActionResult CreateTicket([FromBody] Ticket ticket)
        {
            var createdTicket = _ticketService.CreateTicket(ticket);
            return CreatedAtAction(nameof(GetTicket), new { id = createdTicket.IdTicket }, createdTicket);
        }
    }
}
