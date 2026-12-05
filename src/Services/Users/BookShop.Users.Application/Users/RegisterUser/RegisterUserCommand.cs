using Ardalis.Result;
using BookShop.Users.Application.Abstractions.Data;
using BookShop.Users.Application.Abstractions.Identity;
using BookShop.Users.Domain.Users;
using BuildingBlocks.Application.CQRS;

namespace BookShop.Users.Application.Users.RegisterUser;

public sealed record RegisterUserCommand(
    string UserName,
    string Email,
    string Password
) : ICommand<Guid>;

public sealed class RegisterUserCommandHandler(
    IUsersDbContext usersDbContext,
    IUnitOfWork unitOfWork,
    IIdentityProvider identityProvider
) : ICommandHandler<RegisterUserCommand, Guid>
{
    public async ValueTask<Result<Guid>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        Result<string> result = await identityProvider.CreateUserAsync(
            new UserModel(request.UserName, request.Email, request.Password),
            cancellationToken
        );

        if (!result.IsSuccess)
        {
            return Result.Error();
        }

        var user = User.Create(request.UserName, request.Email, result.Value);

        usersDbContext.Users.Add(user);
        usersDbContext.Roles.Attach(Role.Member);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
