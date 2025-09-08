using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Web.Domain.Interfaces
{
    public interface IUnityOfWork
    {
        IRepositoryUser repositoryUser { get; }
        IRepositoryConta repositoryConta { get; }
        IRepositoryContaUser repositoryContaUsuario { get; }
        IRepositoryContasUsuarioView repositoryContasUsuarioView { get; }
        Task Commit();
    }
}
