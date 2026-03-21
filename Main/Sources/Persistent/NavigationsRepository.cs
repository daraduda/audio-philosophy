using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Model;
using Model.Filters;
using Persistent.Interfaces;
using BizicoSoft.Core.Paging;

namespace Persistent
{
	public class NavigationsRepository : BaseRepository<Navigations>, INavigationsRepository
	{
		public NavigationsRepository(DbContext dbContext)
			: base(dbContext)
		{
		}

		public IList<Navigations> GetNavigations(NavigationsFilter filter)
		{

			IList<Navigations> navigations = _dbSet.Where(n => n.Partition == filter.Partition && n.Translations.FirstOrDefault().LanguageCode == filter.CultureInfo.Name).ToList();

			return navigations;
		}

		public Navigations GetNavigations(int id)
		{
			return _dbSet.SingleOrDefault(n => n.Id == id);
		}

		public Navigations GetNavigationsByFilter(NavigationsFilter filter)
		{
			return _dbSet.SingleOrDefault(n => n.Translations.Single().UrlCode == filter.UrlCode);
		}

		public PagedList<Navigations> GetAllNavigations(NavigationsFilter filter)
		{
			int count = GetNavigationsCount(filter);

			IEnumerable<Navigations> navigations = _dbSet.OrderByDescending(n => n.CreateDate);

			return new PagedList<Navigations>(navigations, filter.PageNumber, filter.PageSize, count);
		}

		public int GetNavigationsCount(NavigationsFilter filter)
		{
			return _dbSet.OrderByDescending(n => n.CreateDate).Count();
		} 
	}
}