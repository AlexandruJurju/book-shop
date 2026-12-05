using BuildingBlocks.Application.EventBus;

namespace BookShop.Users.IntegrationEvents;

public sealed record UserRegisteredIntegrationEvent(
    DateTime OccurredAtUtc,
    Guid UserId,
    string Email
) : IntegrationEvent(Guid.CreateVersion7(), OccurredAtUtc);
