using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Entidades;

namespace Web.Domain.Interfaces
{
    public interface IRepositoryContasUsuarioView
    {
        Task<List<ContasUsuariosView>> GetAll();
    }
}
