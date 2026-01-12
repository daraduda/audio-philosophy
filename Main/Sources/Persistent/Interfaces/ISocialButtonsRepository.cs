using BizicoSoft.Core.Paging;

using Model;
using Model.Filters;

namespace Persistent.Interfaces
{
	public interface ISocialButtonsRepository : IRepository<SocialButtons>
	{
		SocialButtons GetSocialButton(int id);
		PagedList<SocialButtons> GetSocialButtons(SocialButtonsFilter filter);
	}
}