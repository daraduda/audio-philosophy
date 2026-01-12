using System;
using System.Collections.Generic;
using System.Globalization;

using BizicoSoft.Core.Paging;

using Model.Translation;

namespace Model.Filters
{
	public class HtmlContentsFilter
	{
		public HtmlContentsFilter()
		{
			Year = DateTime.Now.Year;
		}

		public string UrlCode { get; set; }

		public PagedList<HtmlContents> HtmlContents { get; set; }

		public IList<HtmlContentsTranslations> HtmlContentsTranslations { get; set; }

		public int TotalItemCount { get; set; }

		public int TotalPageCount { get; set; }

		public int CurrentPageIndex { get; set; }

		public int Year { get; set; }

		public int PageNumber { get; set; }

		public int PageSize { get; set; }

		public CultureInfo CultureInfo { get; set; } 
	}
}