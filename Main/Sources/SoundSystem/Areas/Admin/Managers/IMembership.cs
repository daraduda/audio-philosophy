using Model;

namespace SoundSystem.Areas.Admin.Managers
{
	public interface IMembership
	{
		Users LogOn(string login, string password);
		void LogOff();
		bool InitUser(); 
	}
}