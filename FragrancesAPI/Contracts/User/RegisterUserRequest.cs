namespace Fragrances.API.Contracts.User
{
    public record RegisterUserRequest(
    string UserName,
    string Email,
    string Password);
}
