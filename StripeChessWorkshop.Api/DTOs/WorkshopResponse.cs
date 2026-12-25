namespace StripeChessWorkshop.Api.DTOs;

public record WorkshopResponse
{
    public Guid Id { get; init; }
    public required string Title { get; init; }
    public DateTimeOffset StartsAt { get; init; }
    public decimal Price { get; init; }
    public int AvailableSeats { get; init; }
}