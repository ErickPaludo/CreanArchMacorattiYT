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
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        public BaseRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Create(T entity)
        {
            entity.DateCreated = DateTimeOffset.Now;
            _context.Set<T>().Add(entity);
        }
        public void Update(T entity)
        {
           entity.DateUpdated = DateTimeOffset.Now;
            _context.Set<T>().Update(entity);
        }
        public void Delete(T entity)
        {
            entity.DateDeletd = DateTimeOffset.Now;
            _context.Set<T>().Remove(entity);
        }
        public async Task<T> Get(Guid id, CancellationToken cancellation)
        {
            return await _context.Set<T>().FirstOrDefaultAsync(x => x.Id == id, cancellation);
        }
        public async Task<List<T>> GetAll(CancellationToken cancellation)
        {
            return await _context.Set<T>().ToListAsync(cancellation);
        }
    }
}
