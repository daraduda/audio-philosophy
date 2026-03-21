using System.Collections.Generic;
using System.Globalization;
using BizicoSoft.Core.Paging;
using Model.Translation;

namespace Model.Filters
{
	public class NavigationsFilter
	{
		public ModelEnums.PartitionEnum Partition { get; set; }

		public ModelEnums.NavigationLevelEnum NavigationLevel { get; set; }

		public string Level1 { get; set; }

		public string Level2 { get; set; }

		public string UrlCode { get; set; }

		public bool IsActive { get; set; }

		public PagedList<Navigations> Navigations { get; set; }

		public Navigations Navigation { get; set; }

		public IList<NavigationsTranslations> NavigationsTranslations { get; set; }

		public NavigationsTranslations NavigationsTranslation { get; set; }

		public int TotalItemCount { get; set; }

		public int TotalPageCount { get; set; }

		public int CurrentPageIndex { get; set; }

		public int PageNumber { get; set; }

		public int PageSize { get; set; }

		public CultureInfo CultureInfo { get; set; } 
	}
}