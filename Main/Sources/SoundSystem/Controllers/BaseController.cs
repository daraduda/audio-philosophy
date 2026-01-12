using System.Web.Mvc;
using Persistent.Managers;

namespace SoundSystem.Controllers
{
	public class BaseController : Controller
	{
		private readonly IManagerRepository _managerRepository = new ManagerRepository();

		protected IManagerRepository ManagerRepository
		{
			get
			{
				return _managerRepository;
			}
		}

		public virtual ActionResult GetStatic(int id)
		{
			return HttpNotFound();
		}
	}
}