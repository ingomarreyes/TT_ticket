using TT_ticket.Interfaces;
using TT_ticket.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();


var app = builder.Build();


app.MapGet("/", () => "Hello World!");


app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mi API Tickets V1");
    c.RoutePrefix = ""; 
});
app.Run();
