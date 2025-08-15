using Microsoft.EntityFrameworkCore;
using Student_DAL.Data;

namespace T_DAL.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            this._context = context;
            _dbSet = context.Set<T>();
        }


        public IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public T GetById(int id)
        {
            var entity = _dbSet.Find(id);
            if (entity != null)
                return entity;
            else
                return null;
        }

        public void Add(T entity)
        {

            _dbSet.Add(entity);
            Save();
        }

        public void Update(T entity)
        {
            
            if (entity != null)
            {
                _dbSet.Update(entity);
                Save();
            }
        }

        public void Delete(int id)
        {

            var std = _dbSet.Find(id);

            if (std != null)
            {
                _dbSet.Remove(std);
                Save();
            }


        }

        public void Save()
        {
            _context.SaveChanges();
        }





    }


}
