using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Interfaces;
using Persistence;

namespace Infrastructure.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _db;
        public GenericRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<T>> GetAllAsync() => await _db.Set<T>().ToListAsync();

        public async Task<T?> GetAsync(params object[] keyValues) => await _db.Set<T>().FindAsync(keyValues).AsTask();

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _db.Set<T>().Where(predicate).ToListAsync();

        public async Task AddAsync(T entity) => await _db.Set<T>().AddAsync(entity);

        public void Remove(T entity) => _db.Set<T>().Remove(entity);
    }
}
