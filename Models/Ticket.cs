using System.ComponentModel.DataAnnotations;

namespace TT_ticket.Models
{
    public class Ticket
    {
        [Key] 
        public int IdTicket { get; set; } 

        [Required]
        public int IdUser { get; set; } 

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } 

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } 
    }

}

