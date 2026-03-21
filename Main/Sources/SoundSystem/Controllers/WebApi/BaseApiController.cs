using Microsoft.AspNetCore.Mvc;
using Persistent.Managers;

namespace SoundSystem.Controllers.WebApi
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public partial class BaseApiController : ControllerBase
    {
        private readonly IManagerRepository _managerRepository = new ManagerRepository();

        public IManagerRepository ManagerRepository
        {
            get { return _managerRepository; }
        }
    }
}
