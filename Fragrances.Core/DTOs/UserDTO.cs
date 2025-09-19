using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fragrances.Core.DTOs
{
    public class UserDTO
    {
        private UserDTO (Guid id, string userName, string email, string passwordHash)
        {
            Id = id;
            UserName = userName;
            Email = email;
            PasswordHash = passwordHash;
        }

        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public static UserDTO Create(Guid id, string username, string email, string passwordHash)
        {
            return new UserDTO(id,username,email,passwordHash);
        }
    }
}
