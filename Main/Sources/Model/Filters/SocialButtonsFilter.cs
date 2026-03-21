using BizicoSoft.Core.Paging;

namespace Model.Filters
{
	public class SocialButtonsFilter
	{
		public PagedList<SocialButtons> SocialButtons { get; set; }

		public bool GetActiveButtons { get; set; }
	}
}
