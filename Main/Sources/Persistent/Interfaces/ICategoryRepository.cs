using System.Collections.Generic;
using BizicoSoft.Core.Paging;
using Model;
using Model.Filters;

namespace Persistent.Interfaces
{
	public interface ICategoryRepository : IRepository<Category>
	{
	    IList<Category> GetCategories();

        PagedList<Category> GetCategories(CategoryFilter filter);

		Category GetCategory(int id);

		Category GetCategory(string name);
	}
}