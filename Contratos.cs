using System;

namespace Contracts
{
    public record OrderPlacedEvent(
    string OrderId,
    string UserId,
    string GameId,
    decimal Price,
    DateTime PlacedAtUtc);

    public enum PaymentStatus { Approved, Rejected }

    public record PaymentProcessedEvent(
        string OrderId,
        string UserId,
        string GameId,
        decimal Price,
        PaymentStatus Status,
        string? Reason,
        DateTime ProcessedAtUtc);

    public record UserCreatedEvent(
        string UserId,
        string Email,
        string Name,
        DateTime CreatedAtUtc);

}
