using CleanMacoratti.Dependencies.Contexto;
using CleanMacoratti.Domain.Entidades;
using CleanMacoratti.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanMacoratti.Dependencies.Repositorios
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User> GetByEmail(string email, CancellationToken cancellation)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Email == email, cancellation);
        }
    }
}
