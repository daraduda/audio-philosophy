using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using BizicoSoft.Core.Paging;
using Model;
using Model.Filters;
using Persistent.Interfaces;

namespace Persistent
{
	public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
	{
		public CategoryRepository(DbContext dataContext) : base(dataContext)
		{
		}

	    public IList<Category> GetCategories()
	    {
	        return _dbSet.Include(c => c.Translations).ToList();
	    }

	    public PagedList<Category> GetCategories(CategoryFilter filter)
		{
		    int count = GetGategoriesCount(filter);

            IEnumerable<Category> categories = _dbSet.Include(c => c.Translations).Where(n => n.Translations.FirstOrDefault().LanguageCode == filter.CultureInfo.Name).OrderByDescending(n => n.CreateDate).Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize);
            
            return new PagedList<Category>(categories, filter.PageNumber, filter.PageSize, count);
		}

		public Category GetCategory(int id)
		{
		    return _dbSet.Include(c => c.Translations).Include(c => c.Items).Where(c=>c.Id == id).SingleOrDefault();
        }

		public Category GetCategory(string name)
		{
		    return new Category();
		}

	    public int GetGategoriesCount(CategoryFilter filter)
	    {
            return _dbSet.OrderByDescending(n => n.CreateDate).Count(n => n.Translations.FirstOrDefault().LanguageCode == filter.CultureInfo.Name);
        }
    }
}