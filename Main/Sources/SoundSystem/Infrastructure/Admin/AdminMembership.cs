using System;
using BizicoSoft.Core.Paging;
using BizicoSoft.Solution.Web.Cookie;
using Model;
using Model.Filters;
using Persistent.Managers;

namespace SoundSystem.Infrastructure.Admin
{
    public class AdminMembership
    {
        private ICookieProvider? _cookieProvider;
        private Users? _user;
        private readonly IManagerRepository _managerRepository = new ManagerRepository();

        public Users? LogOn(string login, string password)
        {
            var users = _managerRepository.UsersRepository.GetUser(login, password);
            if (users == null)
                return null;
            CookieProvider.SetValue(AdminConstants.MembershipCookieName, users.Id.ToString(), DateTime.MaxValue);
            return users;
        }

        public void LogOff()
        {
            CookieProvider.Remove(AdminConstants.MembershipCookieName);
            _user = null;
        }

        public bool InitUser()
        {
            var cookieVal = CookieProvider.GetValue(AdminConstants.MembershipCookieName);
            if (!int.TryParse(cookieVal, out int userId) || userId == 0)
                return false;
            _user = _managerRepository.UsersRepository.GetUser(userId);
            return _user != null;
        }

        public Users? GetUser(int userId)
            => _managerRepository.UsersRepository.GetUser(userId);

        public PagedList<Users> GetUsers(UsersFilter filter)
            => _managerRepository.UsersRepository.GetUsers(filter);

        public Users? Users => _user;

        private ICookieProvider CookieProvider
            => _cookieProvider ??= new global::BizicoSoft.Solution.Web.Cookie.CookieProvider();
    }
}
