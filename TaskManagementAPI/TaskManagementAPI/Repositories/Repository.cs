using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.Repositories.Interfaces;

namespace TaskManagementAPI.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<T> _set;

        public Repository(AppDbContext context)
        {
            _context = context;
            _set = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

        public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();

        public IQueryable<T> Query() => _set.AsQueryable();

        public async Task AddAsync(T entity) => await _set.AddAsync(entity);

        public void Update(T entity) => _set.Update(entity);

        public void Delete(T entity)
        {
            // Soft delete: set IsDeleted via reflection
            var prop = typeof(T).GetProperty("IsDeleted");
            if (prop != null) prop.SetValue(entity, true);
            else _set.Remove(entity);
        }

        public async Task SaveAsync() => await _context.SaveChangesAsync();
    }
}
