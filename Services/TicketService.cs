
using Microsoft.Data.SqlClient;
using TT_ticket.Interfaces;
using TT_ticket.Models;

namespace TT_ticket.Services
{
    public class TicketService : ITicketService
    {
        private readonly string _connectionString;

        public TicketService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [Obsolete]
        public IEnumerable<Ticket> GetTickets()
        {
            var tickets = new List<Ticket>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT IdTicket, IdUser, Title, Description FROM TT_TICKET";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        var ticket = new Ticket
                        {
                            IdTicket = (int)reader["IdTicket"],
                            IdUser = (int)reader["IdUser"],
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString()
                        };

                        tickets.Add(ticket);
                    }

                    reader.Close();
                }
            }

            return tickets;
        }

        public Ticket GetTicketById(int id)
        {
            Ticket ticket = null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT IdTicket, IdUser, Title, Description FROM TT_TICKET WHERE IdTicket = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IdTicket", id);
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        ticket = new Ticket
                        {
                            IdTicket = (int)reader["IdTicket"],
                            IdUser = (int)reader["IdUser"],
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString()
                        };
                    }

                    reader.Close();
                }
            }

            return ticket;
        }

        public Ticket CreateTicket(Ticket ticket)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO TT_TICKET (IdUser, Title, Description)
                                 VALUES (@IdUser, @Title, @Description);
                                 SELECT SCOPE_IDENTITY();"; // obtiene el Id generado

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IdUser", ticket.IdUser);
                    command.Parameters.AddWithValue("@Title", ticket.Title);
                    command.Parameters.AddWithValue("@Description", ticket.Description);

                    connection.Open();
                    var newId = Convert.ToInt32(command.ExecuteScalar());
                    ticket.IdTicket = newId;
                }
            }

            return ticket;
        }


    }
}