using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using Model.Interfaces;
using Persistent.Interfaces;

namespace Persistent
{
	public abstract class BaseRepository<T> : IRepository<T> where T : class, IEntity
	{
		protected readonly DbSet<T> _dbSet;
		protected readonly DbContext _dataContext;

		protected BaseRepository(DbContext dataContext)
		{
			_dataContext = dataContext;
            _dbSet = dataContext.Set<T>();

            dataContext.Configuration.LazyLoadingEnabled = false;
		    dataContext.Configuration.ProxyCreationEnabled = false;
        }

        public void Save(T entity)
		{
			_dataContext.Entry(entity).State = entity.Id == 0 ? EntityState.Added : EntityState.Modified;
			_dataContext.SaveChanges();
        }

		public void Remove(T entity)
		{
            _dbSet.Remove(entity);
            _dataContext.SaveChanges();
        }

		public void Remove(int id)
		{
			T entity = GetById(id);
			_dbSet.Remove(entity);
			_dataContext.SaveChanges();
		}

        public IQueryable<T> SearchFor(Expression<Func<T, bool>> predicate)
		{
			return _dbSet.Where(predicate);
		}

		public IQueryable<T> GetAll()
		{
			return _dbSet;
		}

		public T GetById(int id)
		{
			// Sidenote: the == operator throws NotSupported Exception!
			// 'The Mapping of Interface Member is not supported'
			// Use .Equals() instead
			return _dbSet.Single(e => e.Id.Equals(id));
		}

	    public IList<T> GetAllById(int id)
	    {
	        return _dbSet.Where(e => e.Id.Equals(id)).ToList();
	    }
    }
}