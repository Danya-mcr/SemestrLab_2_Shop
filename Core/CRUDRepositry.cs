using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public abstract class CRUDRepository<T> : IRepository<T> where T : class, IPrimary
    {
        protected readonly DbSet<T> dbSet;
        public AbstractContext<T> context;

        public CRUDRepository(AbstractContext<T> cntxt)
        {
            context = cntxt;
            dbSet = cntxt.Entities;
        }

        public virtual void Create(T entity)
        {
            dbSet.Add(entity);
            context.SaveChanges();
        }
        public T ReadById(Guid id)
        {
            return dbSet.AsNoTracking().FirstOrDefault(e => e.Id == id);
        }

        public List<T> ReadAll()
        {
            return dbSet.AsNoTracking().ToList();
        }

        public void Update(T entity)
        {
            dbSet.Update(entity);
            context.SaveChanges();
        }

        public void Delete(Guid id)
        {
            var e = dbSet.Find(id);
            if (e != null)
            {
                dbSet.Remove(e);
                context.SaveChanges();
            }
        }

        public T ReadLast()
        {
            return dbSet.OrderByDescending(e => EF.Property<long>(e, "Id")).FirstOrDefault();
        }

    }
}
