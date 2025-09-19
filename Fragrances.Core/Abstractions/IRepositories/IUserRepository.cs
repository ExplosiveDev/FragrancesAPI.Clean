using Fragrances.Core.DTOs;

namespace Fragrances.Persistence.Repositories
{
    public interface IUserRepository
    {
        Task Add(UserDTO user);
        Task<UserDTO> GetByEmail(string email);
    }
}