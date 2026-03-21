using System.Collections.Generic;
using BizicoSoft.Core.Paging;

using Model;

using Model.Filters;

namespace Persistent.Interfaces
{
	public interface IHtmlContentRepository : IRepository<HtmlContents>
	{
		IList<HtmlContents> GetHtmlContents();

		HtmlContents GetHtmlContent(int id);

		HtmlContents GetHtmlContent(string htmlCode);

		PagedList<HtmlContents> GetHtmlContents(HtmlContentsFilter filter);

		HtmlContents GetHtmlContentsByFilter(HtmlContentsFilter filter);
	}
}