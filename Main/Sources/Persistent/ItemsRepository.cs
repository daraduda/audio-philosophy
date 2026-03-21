using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Model;
using Persistent.Interfaces;
using BizicoSoft.Core.Paging;
using Model.Filters;

namespace Persistent
{
	public class ItemsRepository : BaseRepository<Items>, IItemsRepository
	{
		public ItemsRepository(DbContext dataContext) : base(dataContext)
		{

		}

		public IList<Items> GetAllItems()
		{
			IList<Items> items = _dbSet
			    .Include(c => c.Category)
                .Include(c => c.Category.Translations)
                .Include(c => c.Features)
			    .Include(c => c.Photos)
		        .ToList();

			return items;
		}

		public Items GetItems(int id)
		{
			Items item = _dbSet
                .Include(c => c.Category)
                .Include(c => c.Category.Translations)
                .Include(c => c.Photos)
                .Include(c => c.Features)
                .SingleOrDefault(i => i.Id == id);

			return item;
		}

		public IList<Items> GetItemsByCategory(int categoryId)
		{
			IList<Items> items = _dbSet.Where(s => s.Category.Id == categoryId)
                .Include(c => c.Category)
			    .Include(c => c.Category.Translations)
                .Include(c => c.Photos)
                .Include(c => c.Features)
                .ToList();

            return items;
		}

        public PagedList<Items> GetItemsByCategory(int categoryId, ItemFilter filter)
        {
            int count = GetItemsCount(categoryId, filter);

            IEnumerable<Items> items = _dbSet.Where(s => s.Category.Id == categoryId)
                .Include(c => c.Category)
                .Include(c => c.Category.Translations)
                .Include(c => c.Photos)
                .Include(c => c.Features)
                .ToList();

            return new PagedList<Items>(items.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize), filter.PageNumber, filter.PageSize, count);
        }

        public int GetItemsCount(int categoryId, ItemFilter filter)
        {
            return _dbSet.Where(n => n.Category.Id == categoryId).Count();
        }
    }
}