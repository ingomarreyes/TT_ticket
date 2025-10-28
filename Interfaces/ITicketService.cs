using TT_ticket.Models;

namespace TT_ticket.Interfaces
{
    public interface ITicketService
    {
        IEnumerable<Ticket> GetTickets();
        Ticket GetTicketById(int id);
        Ticket CreateTicket(Ticket ticket);
    }
}
