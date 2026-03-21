using System;
using Microsoft.AspNetCore.Mvc;
using Persistent.Managers;
using SoundSystem.Areas.Admin.Managers;

namespace SoundSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BaseController : Controller
    {
        protected readonly Membership _membership = new Membership();
        private readonly IManagerRepository _managerRepository = new ManagerRepository();

        public IManagerRepository ManagerRepository
        {
            get { return _managerRepository; }
        }

        public void ClearCookie(bool isAllClear)
        {
            if (isAllClear)
            {
                foreach (var key in Request.Cookies.Keys)
                {
                    Response.Cookies.Delete(key);
                }
            }
        }
    }
}
