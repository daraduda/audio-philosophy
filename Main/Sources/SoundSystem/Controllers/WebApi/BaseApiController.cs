using System.Web.Http;
using Persistent.Managers;

namespace SoundSystem.Controllers.WebApi
{
	public partial class BaseApiController : ApiController
	{
		private readonly IManagerRepository _managerRepository = new ManagerRepository();

		public IManagerRepository ManagerRepository
		{
			get
			{
				return _managerRepository;
			}
		}
	}
}
