using Fragrances.Core.DTOs;

namespace Fragrances.Infrastructure
{
    public interface IJwtProvider
    {
        string GenerateToken(UserDTO user);
    }
}