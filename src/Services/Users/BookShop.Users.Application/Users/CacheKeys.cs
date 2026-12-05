namespace BookShop.Users.Application.Users;

public static class CacheKeys
{
    private const string Prefix = "users";

    public static string ById(Guid id) => $"{Prefix}:{id}";
}
