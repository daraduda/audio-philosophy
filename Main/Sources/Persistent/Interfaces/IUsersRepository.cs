using BizicoSoft.Core.Paging;
using Model;
using Model.Filters;

namespace Persistent.Interfaces
{
	public interface IUsersRepository : IRepository<Users>
	{
		Users? GetUser(string login, string password);
		PagedList<Users> GetUsers(UsersFilter filter);
		Users GetUser(int id);

	}
}