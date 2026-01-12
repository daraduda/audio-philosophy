using System;
using System.Web;
using System.Web.Mvc;

using Persistent.Managers;

using SoundSystem.Areas.Admin.Managers;

namespace SoundSystem.Areas.Admin.Controllers
{
	[HandleError]
	public class BaseController : Controller
	{
		protected readonly Membership _membership = new Membership();
		private readonly IManagerRepository _managerRepository = new ManagerRepository();

		public IManagerRepository ManagerRepository
		{
			get
			{
				return _managerRepository;
			}
		}

		public void ClearCookie(bool isAllClear)
		{
			int limit = Request.Cookies.Count;

			if (isAllClear)
			{
				for (int i = 0; i < limit; i++)
				{
					string cookieName = Request.Cookies[i].Name;
					var aCookie = new HttpCookie(cookieName) { Expires = DateTime.Now.AddDays(-1) };
					Response.Cookies.Add(aCookie);
				}
			}
		}
	}
}