using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Model;
using Persistent.Interfaces;
using BizicoSoft.Core.Paging;
using Model.Filters;

namespace Persistent
{
	public class ItemsPhotosRepository : BaseRepository<ItemsPhotos>, IItemsPhotosRepository
    {
		public ItemsPhotosRepository(DbContext dataContext) : base(dataContext)
		{

		}

        public ItemsPhotos GetItemsPhotos(int id)
        {
            ItemsPhotos itemsPhotos = _dbSet.SingleOrDefault(i => i.ItemsId == id);

            return itemsPhotos;
        }

        public IList<ItemsPhotos> GetAllItemsPhotos(int id)
		{
		    IList<ItemsPhotos> list = _dbSet.Include(i => i.Items.Id == id).Where(i => i.ItemsId == id).ToList();

			return list;
		}
    }
}