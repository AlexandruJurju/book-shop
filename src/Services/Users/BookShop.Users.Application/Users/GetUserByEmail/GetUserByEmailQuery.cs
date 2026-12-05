using Ardalis.Result;
using BookShop.Users.Application.Abstractions.Data;
using BookShop.Users.Application.Users.GetUserById;
using BuildingBlocks.Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace BookShop.Users.Application.Users.GetUserByEmail;

public sealed record GetUserByEmailQuery(
    string Email
) : IQuery<UserResponse>;

public sealed class GetUserByEmailQueryHandler(
    IUsersDbContext usersDbContext
) : IQueryHandler<GetUserByEmailQuery, UserResponse>
{
    public async ValueTask<Result<UserResponse>> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
    {
        UserResponse? user = await usersDbContext.Users
            .Where(user => user.Email == request.Email)
            .Select(user => UserResponse.From(user))
            .SingleOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return Result.NotFound("User not found");
        }

        return user;
    }
}
