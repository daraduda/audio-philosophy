using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;

using BizicoSoft.Core.Paging;

using Model;
using Model.Filters;

using Persistent.Interfaces;

namespace Persistent
{
	public class UsersRepository : BaseRepository<Users>, IUsersRepository
	{
		public UsersRepository(DbContext dbContext)
			: base(dbContext)
		{
		}

		public Users GetUser(string login, string password)
		{
			var user = _dbSet.SingleOrDefault(u => u.Login == login && u.Password == password);

		    if (user == null)
		        throw new KeyNotFoundException("Could not retrieve the specified user from the database.");

            return user;
		}

		public PagedList<Users> GetUsers(UsersFilter filter)
		{
			int count = GetUsersCount();

			IEnumerable<Users> users = _dbSet.OrderByDescending(n => n.CreateDate).Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize);

			return new PagedList<Users>(users, filter.PageNumber, filter.PageSize, count);
		}

		public Users GetUser(int id)
		{
			var user = _dbSet.Find(id);
		    
            if(user == null)
		        throw new KeyNotFoundException("Could not retrieve the specified user from the database.");

            return user;
		}

		private int GetUsersCount()
		{
			return _dbSet.OrderByDescending(n => n.CreateDate).Count();
		}
	}
}