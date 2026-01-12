using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Persistent.Interfaces
{
	public interface IRepository<T>
	{
		void Save(T entity);
		void Remove(T entity);
		void Remove(int id);
        IQueryable<T> SearchFor(Expression<Func<T, bool>> predicate);
		IQueryable<T> GetAll();
		T GetById(int id);
	}
}