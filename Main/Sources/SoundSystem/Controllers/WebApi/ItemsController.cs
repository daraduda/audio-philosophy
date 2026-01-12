using System.Collections.Generic;
using Model;

namespace SoundSystem.Controllers.WebApi
{
	public class ItemsController : BaseApiController
	{
		public IList<Items> GetItemsByCategory(int id)
		{
			IList<Items> items = ManagerRepository.ItemsRepository.GetItemsByCategory(id);

			return items;
		}

		public Items GetItems(int id)
		{
			Items items = ManagerRepository.ItemsRepository.GetItems(id);

			return items;
		}
	}
}