namespace RaizesNordeste.Domain.Errors;

public static class ErrorCodes
{
    public static class Profiles
    {
        public const string NameRequired = "profile.name.required";
        public const string NameAlreadyExists = "profile.name.already_exists";
    }

    public static class Permissions
    {
        public const string NotFound = "permission.not_found";
    }

    public static class Users
    {
        public const string NotFound = "user.not_found";
        public const string InvalidCredentials = "user.invalid_credentials";
    }

    public static class Orders
    {
        public const string NotFound = "order.not_found";
    }

    public static class Products
    {
        public const string InsufficientStock = "product.insufficient_stock";
    }
}