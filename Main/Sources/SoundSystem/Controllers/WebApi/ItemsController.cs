using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace SoundSystem.Controllers.WebApi
{
	public class ItemsController : BaseApiController
	{
		[HttpGet("getitemsbycategory/{id}")]
		public IList<Items> GetItemsByCategory(int id)
		{
			IList<Items> items = ManagerRepository.ItemsRepository.GetItemsByCategory(id);

			return items;
		}

		[HttpGet("getitems/{id}")]
		public Items GetItems(int id)
		{
			Items items = ManagerRepository.ItemsRepository.GetItems(id);

			return items;
		}
	}
}