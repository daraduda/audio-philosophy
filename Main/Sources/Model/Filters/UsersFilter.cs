using System.Globalization;

using BizicoSoft.Core.Paging;

namespace Model.Filters
{
	public class UsersFilter
	{
		public bool ExpandFilterValue { get; set; }

		public Users User { get; set; }

		public PagedList<Users> Users { get; set; }

		public int TotalItemCount { get; set; }

		public int TotalPageCount { get; set; }

		public int CurrentPageIndex { get; set; }

		public int PageNumber { get; set; }

		public int PageSize { get; set; }

		public CultureInfo CultureInfo { get; set; }
	}
}