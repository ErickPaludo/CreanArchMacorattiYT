using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Web.Domain.Interfaces;

namespace Web.Persistence
{
    public class UnitOfWork : IUnityOfWork
    {
        private readonly AppDbContext _context;
        private IRepositoryUser _repositoryUser;
        private IRepositoryConta _repositoryConta;
        private IRepositoryContaUser _repositoryContaUser;
        private IRepositoryContasUsuarioView _repositoryContaUserView;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IRepositoryUser repositoryUser{ get { return _repositoryUser = _repositoryUser ?? new RepositoryUser(_context); } }
        public IRepositoryConta repositoryConta { get { return _repositoryConta = _repositoryConta ?? new RepositoryConta(_context); } }
        public IRepositoryContaUser repositoryContaUsuario { get { return _repositoryContaUser = _repositoryContaUser ?? new RepositoryContaUser(_context); } } 
        public IRepositoryContasUsuarioView repositoryContasUsuarioView { get { return _repositoryContaUserView = _repositoryContaUserView ?? new RepositoryContasUsuarioView(_context); } }

        public async Task Commit()
        {
            await  _context.SaveChangesAsync();
        }
    }
}
