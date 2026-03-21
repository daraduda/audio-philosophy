using BizicoSoft.Core.Paging;

using Model;
using Model.Filters;

namespace Persistent.Interfaces
{
	public interface ISocialBarsRepository : IRepository<SocialBars>
	{
		PagedList<SocialBars> GetSocialBarsItems(SocialBarsFilter filter);
	}
}