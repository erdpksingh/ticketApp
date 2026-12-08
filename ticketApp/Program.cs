using Microsoft.EntityFrameworkCore;
using ticketApp.DbContexts;
using ticketApp.TicketService.Repository;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("TicketDb")
    ?? throw new InvalidOperationException("TicketDb connection string is missing.");

builder.Services.AddDbContext<TicketDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<TicketRepository>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "Ticket App is running");
app.MapControllers();

app.Run();