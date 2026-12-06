using System.Linq.Expressions;
using BookShop.Users.Contracts;
using BookShop.Users.Domain.Users;

namespace BookShop.Users.Application.Users;

public static class UserProjections
{
    public static Expression<Func<User, UserResponse>> ToResponse()
    {
        return user => new UserResponse(
            user.Id,
            user.Username,
            user.Email
        );
    }
}
