using AutoMapper;
using Fragrances.Core.DTOs;
using Fragrances.Persistence.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fragrances.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly FragrancesDbContext _context;
        private readonly IMapper _mapper;

        public UserRepository(FragrancesDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task Add(UserDTO user)
        {

            var userEntity = new UserEntity()
            {
                Id = user.Id,
                UserName = user.UserName,
                PasswordHash = user.PasswordHash,
                Email = user.Email,
            };

            await _context.Users.AddAsync(userEntity);
            await _context.SaveChangesAsync();
        }

        public async Task<UserDTO> GetByEmail(string email)
        {
            var UserEntity = await _context.Users.
                AsNoTracking().
                FirstOrDefaultAsync(u => u.Email == email);

            if (UserEntity != null)
                return _mapper.Map<UserDTO>(UserEntity);

            return null;
        }
    }
}
