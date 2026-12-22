using Ardalis.Result;
using BookShop.Users.Application.Abstractions.Data;
using BookShop.Users.Contracts;
using BookShop.Users.Domain.Users;
using BuildingBlocks.Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace BookShop.Users.Application.Users.GetUserById;

public sealed record GetUserByIdQuery(
    Guid UserId
) : IQuery<UserResponse>, ICacheableQuery
{
    public string Key => CacheKeys.ById(UserId);
    public TimeSpan Expiration => TimeSpan.FromMinutes(5);
}

public sealed class GetUserByIdQueryHandler(
    IUsersDbContext usersDbContext
) : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    public async ValueTask<Result<UserResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        UserResponse? user = await usersDbContext.Users
            .Where(user => user.Id == request.UserId)
            .Select(UserProjections.ToResponse())
            .SingleOrDefaultAsync(cancellationToken);

        if (user == null)
        {
            return Result.NotFound(UserErrors.NotFound(request.UserId));
        }

        return user;
    }
}
