using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Entidades;
using Web.Domain.Interfaces;

namespace Web.Persistence
{
    public class RepositoryContaUser : RepositoryBase<ContaUser>, IRepositoryContaUser
    {
        public RepositoryContaUser(AppDbContext context) : base(context)
        {
        }
    }
}
