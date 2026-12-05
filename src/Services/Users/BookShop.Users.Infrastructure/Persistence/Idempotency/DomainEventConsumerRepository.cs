using System.Data.Common;
using BookShop.Shared;
using BookShop.Shared.Aspire;
using BookShop.Users.Application.Abstractions.Idempotency;
using BuildingBlocks.Application.Abstractions.Data;
using BuildingBlocks.Infrastructure.Outbox;
using Dapper;

namespace BookShop.Users.Infrastructure.Persistence.Idempotency;

internal sealed class DomainEventConsumerRepository(
    IDbConnectionFactory dbConnectionFactory
) : IDomainEventConsumerRepository
{
    public async Task<bool> ExistsAsync(Guid id, string consumerName, CancellationToken cancellationToken)
    {
        await using DbConnection dbConnection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql =
            $"""
             SELECT EXISTS(
                 SELECT 1
                 FROM {ServiceNames.Users}.outbox_message_consumers
                 WHERE outbox_message_id = @OutboxMessageId AND
                       name = @Name
             )
             """;

        var consumer = new OutboxMessageConsumer(id, consumerName);

        return await dbConnection.ExecuteScalarAsync<bool>(sql, consumer);
    }

    public async Task AddAsync(Guid id, string consumerName, CancellationToken cancellationToken)
    {
        await using DbConnection dbConnection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql =
            $"""
             INSERT INTO {ServiceNames.Users}.outbox_message_consumers(outbox_message_id, name)
             VALUES (@OutboxMessageId, @Name)
             """;

        var inboxMessageConsumer = new OutboxMessageConsumer(id, consumerName);

        await dbConnection.ExecuteAsync(sql, inboxMessageConsumer);
    }
}
