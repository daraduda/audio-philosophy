using System.Collections.Generic;
using Model;
using Model.Filters;
using BizicoSoft.Core.Paging;

namespace Persistent.Interfaces
{
	public interface IItemsPhotosRepository : IRepository<ItemsPhotos>
	{
	    ItemsPhotos GetItemsPhotos(int id);

        IList<ItemsPhotos> GetAllItemsPhotos(int id);
    }
}