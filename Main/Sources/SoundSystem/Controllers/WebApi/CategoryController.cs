using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace SoundSystem.Controllers.WebApi
{
	public class CategoryController : BaseApiController
	{
		[HttpGet("get")]
		public IEnumerable<Category> Get()
		{
			IList<Category> categories = ManagerRepository.CategoryRepository.GetCategories();

			return categories;
		}

		[HttpGet("{id}")]
		public Category Get(int id)
		{
			Category category = ManagerRepository.CategoryRepository.GetCategory(id);

			return category;
		}
	}
}
