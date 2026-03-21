using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;

using BizicoSoft.Core.Paging;

using Model;
using Model.Filters;

using Persistent.Interfaces;

namespace Persistent
{
	public class HtmlContentsRepository : BaseRepository<HtmlContents>, IHtmlContentRepository
	{
		public HtmlContentsRepository(DbContext dataContext) : base(dataContext)
		{
		}

		public IList<HtmlContents> GetHtmlContents()
		{
			IList<HtmlContents> htmlContents = _dbSet.Include(c => c.Translations).ToList();

			return htmlContents;
		}

		public HtmlContents GetHtmlContent(int id)
		{
		    HtmlContents htmlContent = _dbSet.Include(c => c.Translations).SingleOrDefault(c => c.Id == id);

		    return htmlContent;
        }

        public HtmlContents GetHtmlContent(string htmlCode)
		{
			HtmlContents htmlContent = _dbSet.Include(c => c.Translations).SingleOrDefault(c => c.CodeName == htmlCode);

			return htmlContent;
		}

		public PagedList<HtmlContents> GetHtmlContents(HtmlContentsFilter filter)
		{
			int count = GetHtmlContentsCount(filter);

			IEnumerable<HtmlContents> htmlContents = _dbSet.Include(c => c.Translations).OrderByDescending(n => n.CreateDate).Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).Where(n => n.Translations.FirstOrDefault().LanguageCode == filter.CultureInfo.Name);

			return new PagedList<HtmlContents>(htmlContents, filter.PageNumber, filter.PageSize, count);
		}

		public HtmlContents GetHtmlContentsByFilter(HtmlContentsFilter filter)
		{
			return _dbSet.Include(c => c.Translations).SingleOrDefault(n => n.CodeName == filter.UrlCode);
		}

		public int GetHtmlContentsCount(HtmlContentsFilter filter)
		{
			return _dbSet.OrderByDescending(n => n.CreateDate).Count(n => n.Translations.FirstOrDefault().LanguageCode == filter.CultureInfo.Name);
		}
	}
}