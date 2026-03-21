using System.Collections.Generic;
using Model;
using Model.Filters;
using BizicoSoft.Core.Paging;

namespace Persistent.Interfaces
{
	public interface IItemsRepository : IRepository<Items>
	{
		IList<Items> GetAllItems();

		Items GetItems(int id);

		IList<Items> GetItemsByCategory(int categoryId);

        PagedList<Items> GetItemsByCategory(int categoryId, ItemFilter filter);
    }
}