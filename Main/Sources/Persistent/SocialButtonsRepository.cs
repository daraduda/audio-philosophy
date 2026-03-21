using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using BizicoSoft.Core.Paging;
using Model;
using Model.Filters;
using Persistent.Interfaces;

namespace Persistent
{
	public class SocialButtonsRepository : BaseRepository<SocialButtons>, ISocialButtonsRepository
	{
		public SocialButtonsRepository(DbContext dbContext) : base(dbContext)
		{
		}

		public SocialButtons GetSocialButton(int id)
		{
		    var socialButton = _dbSet.SingleOrDefault(n => n.Id == id);

		    if (socialButton == null)
		        throw new KeyNotFoundException("Could not retrieve the specified social button from the database.");

            return socialButton;
		}

		public PagedList<SocialButtons> GetSocialButtons(SocialButtonsFilter filter)
		{
			int count = GetSocialButtonsCount();

			IEnumerable<SocialButtons> socialButtons = null;

			socialButtons = filter.GetActiveButtons ? _dbSet.OrderBy(n => n.Order).Where(n => n.IsActive) : _dbSet.OrderBy(n => n.Order);

			return new PagedList<SocialButtons>(socialButtons, 0, 1, count);
		}

		public int GetSocialButtonsCount()
		{
			return _dbSet.OrderByDescending(n => n.CreateDate).Count();
		}
	}
}