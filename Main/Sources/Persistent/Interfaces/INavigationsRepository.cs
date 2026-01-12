using System.Collections.Generic;
using BizicoSoft.Core.Paging;
using Model;
using Model.Filters;

namespace Persistent.Interfaces
{
	public interface INavigationsRepository: IRepository<Navigations>
	{
	    IList<Navigations> GetNavigations(NavigationsFilter filter);

		Navigations GetNavigations(int id);

		Navigations GetNavigationsByFilter(NavigationsFilter filter);

		PagedList<Navigations> GetAllNavigations(NavigationsFilter filter);
	}
}