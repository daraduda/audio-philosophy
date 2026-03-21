using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using BizicoSoft.Core.Paging;
using Model;
using Model.Filters;
using Persistent.Interfaces;

namespace Persistent
{
	public class SocialBarsRepository: BaseRepository<SocialBars>, ISocialBarsRepository
	{
		public SocialBarsRepository(DbContext dbContext) : base(dbContext)
		{
		}

		public PagedList<SocialBars> GetSocialBarsItems(SocialBarsFilter filter)
		{
			int count = GetSocialBarsCount();

			IEnumerable<SocialBars> socialBar = _dbSet.OrderByDescending(n => n.CreateDate);

			return new PagedList<SocialBars>(socialBar, 0, 1, count);
		}

		public int GetSocialBarsCount()
		{
			return _dbSet.OrderByDescending(n => n.CreateDate).Count();
		}
	}
}