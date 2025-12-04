using Zentrium.HospitalManagement.Api.Interfaces;

namespace Zentrium.HospitalManagement.Api.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var property = typeof(T).GetProperty("IsDeleted");
            if (property != null)
            {
                return await _dbSet
                    .Where(e => EF.Property<bool>(e, "IsDeleted") == false)
                    .ToListAsync();
            }

            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetByIdAsync(Guid id)
        {
            var entity = await _dbSet.FindAsync(id);

            var property = typeof(T).GetProperty("IsDeleted");
            if (property != null && entity != null)
            {
                bool isDeleted = (bool)property.GetValue(entity);
                if (isDeleted) return null;
            }

            return entity;
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            var property = typeof(T).GetProperty("IsDeleted");
            if (property != null)
            {
                property.SetValue(entity, true);
                _dbSet.Update(entity);
            }
            else
            {
                _dbSet.Remove(entity);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            var entity = await _dbSet.FindAsync(id);

            var property = typeof(T).GetProperty("IsDeleted");
            if (property != null && entity != null)
            {
                bool isDeleted = (bool)property.GetValue(entity);
                return !isDeleted;
            }

            return entity != null;
        }
    }
}
