using Microsoft.AspNetCore.Mvc;
using Persistent.Managers;

namespace SoundSystem.Controllers
{
    public class BaseController : Controller
    {
        private readonly IManagerRepository _managerRepository = new ManagerRepository();

        protected IManagerRepository ManagerRepository
        {
            get { return _managerRepository; }
        }

        public virtual IActionResult GetStatic(int id)
        {
            return NotFound();
        }
    }
}
