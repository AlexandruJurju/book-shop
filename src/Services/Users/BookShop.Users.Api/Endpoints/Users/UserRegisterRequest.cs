namespace BookShop.Users.Api.Endpoints.Users;

public sealed record UserRegisterRequest(
    string Username,
    string Email,
    string Password
);
