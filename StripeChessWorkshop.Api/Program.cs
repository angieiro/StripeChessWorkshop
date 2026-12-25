using StripeChessWorkshop.Api.DTOs;

var builder = WebApplication.CreateBuilder(args);

List<WorkshopResponse> workshops = new List<WorkshopResponse>
{
    new WorkshopResponse
    {
        Id = Guid.NewGuid(),
        Title = "Chess Basics",
        StartsAt = DateTimeOffset.UtcNow.AddDays(7),
        Price = 39.99m,
        AvailableSeats = 10
    },
    new WorkshopResponse
    {
        Id = Guid.NewGuid(),
        Title = "Advanced Chess Strategies I",
        StartsAt = DateTimeOffset.UtcNow.AddDays(14),
        Price = 79.99m,
        AvailableSeats = 5
    },
    new WorkshopResponse
    {
        Id = Guid.NewGuid(),
        Title = "Advanced Chess Strategies II",
        StartsAt = DateTimeOffset.UtcNow.AddDays(3),
        Price = 89.99m,
        AvailableSeats = 25
    },
    new WorkshopResponse
    {
        Id = Guid.NewGuid(),
        Title = "Advanced Openings",
        StartsAt = DateTimeOffset.UtcNow.AddDays(-5),
        Price = 49.99m,
        AvailableSeats = 15
    }
};

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/workshops", (bool? upcoming) =>
{
    return (upcoming == true
        ? workshops.Where(w => w.StartsAt > DateTimeOffset.UtcNow)
        : workshops).OrderBy(w => w.StartsAt).ToList();
});

app.Run();
