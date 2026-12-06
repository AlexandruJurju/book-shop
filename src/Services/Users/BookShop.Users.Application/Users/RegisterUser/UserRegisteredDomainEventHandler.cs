using Ardalis.Result;
using BookShop.Users.Application.Abstractions.Idempotency;
using BookShop.Users.Application.Users.GetUserById;
using BookShop.Users.Domain.Users.Events;
using BookShop.Users.Contracts;
using BookShop.Users.Contracts.IntegrationEvents;
using BuildingBlocks.Application.EventBus;
using Mediator;
using Microsoft.Extensions.Logging;

namespace BookShop.Users.Application.Users.RegisterUser;

public sealed class UserRegisteredDomainEventHandler(
    IEventBus bus,
    IMediator mediator,
    IDomainEventConsumerRepository consumerRepository,
    ILogger<UserRegisteredDomainEventHandler> logger
) : IdempotentDomainEventHandler<UserRegisteredDomainEvent>(consumerRepository, logger)
{
    protected override async ValueTask HandleIdempotent(UserRegisteredDomainEvent notification, CancellationToken cancellationToken)
    {
        Result<UserResponse> result = await mediator.Send(new GetUserByIdQuery(notification.UserId), cancellationToken);

        if (!result.IsSuccess)
        {
            throw new ApplicationException();
        }

        UserResponse user = result.Value;

        await bus.PublishAsync(
            new UserRegisteredIntegrationEvent(notification.OccurredAtUtc, user.Id, user.Email),
            cancellationToken
        );
    }
}
