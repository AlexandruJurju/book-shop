using Ardalis.Result;
using BookShop.Users.Application.Abstractions.Data;
using BookShop.Users.Application.Users.GetUserById;
using BookShop.Users.Contracts;
using BuildingBlocks.Application.CQRS;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookShop.Users.Application.Users.GetUserByEmail;

public sealed record GetUserByEmailQuery(
    string Email
) : IQuery<UserResponse>;

internal sealed class GetUserByEmailValidator : AbstractValidator<GetUserByEmailQuery>
{
    public GetUserByEmailValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress();
    }
}

public sealed class GetUserByEmailQueryHandler(
    IUsersDbContext usersDbContext
) : IQueryHandler<GetUserByEmailQuery, UserResponse>
{
    public async ValueTask<Result<UserResponse>> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
    {
        UserResponse? user = await usersDbContext.Users
            .Where(user => user.Email == request.Email)
            .Select(UserProjections.ToResponse())
            .SingleOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return Result.NotFound("User not found");
        }

        return user;
    }
}
