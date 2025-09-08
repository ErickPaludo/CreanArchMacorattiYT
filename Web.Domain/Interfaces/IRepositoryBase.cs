using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Web.Domain.Interfaces
{
    public interface IRepositoryBase<T> where T : class 
    {
        public void Create(T entity);
        Task<List<T>> GetAll();
        Task<T> GetById(Expression<Func<T, bool>> predicate);
    }
}
