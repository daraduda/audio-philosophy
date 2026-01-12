using System.Collections.Generic;
using Model;

namespace SoundSystem.Controllers.WebApi
{
	public class CategoryController : BaseApiController
	{
		public IEnumerable<Category> Get()
		{
			IList<Category> categories = ManagerRepository.CategoryRepository.GetCategories();

			return categories;
		}

		public Category Get(int id)
		{
			Category category = ManagerRepository.CategoryRepository.GetCategory(id);

			return category;
		}
	}
}
