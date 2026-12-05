using BookShop.Users.Domain.Users;

namespace BookShop.Users.Application.Users.GetUserById;

public record UserResponse(
    Guid Id,
    string Username,
    string Email
)
{
    public static UserResponse From(User user)
    {
        return new UserResponse(
            user.Id,
            user.Username,
            user.Email
        );
    }
}
