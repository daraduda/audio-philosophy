using Model;

namespace SoundSystem.Areas.Admin.Controllers.Managers.Membership
{
	public interface IMembership
	{
		Users LogOn(string login, string password);
		void LogOff();
		bool InitUser();
	}
}