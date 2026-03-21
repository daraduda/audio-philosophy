using System;
using BizicoSoft.Core.Paging;
using BizicoSoft.Solution.Web.Cookie;
using Model;
using Model.Filters;
using Persistent.Managers;
using SoundSystem.Areas.Admin.Common;
using SoundSystem.Areas.Admin.Controllers.Attributes;

namespace SoundSystem.Areas.Admin.Controllers.Managers.Membership
{
    public class Membership : IMembership
    {
        protected ICookieProvider? _cookieProvider = null;
        protected Users? _user = null;
        private readonly IManagerRepository _managerRepository = new ManagerRepository();

        public Users? LogOn(string login, string password)
        {
            var users = _managerRepository.UsersRepository.GetUser(login, password);
            if (users == null)
                return null;
            CookieProvider.SetValue(Constants.MembershipCookieName, users.Id.ToString(), DateTime.MaxValue);
            return users;
        }

        public void LogOff()
        {
            CookieProvider.Remove(Constants.MembershipCookieName);
            Authenticate.Users = null;
            Authenticate.IsAuthenticate = false;
        }

        public bool InitUser()
        {
            var membershipCookieValue = CookieProvider.GetValue(Constants.MembershipCookieName);
            int.TryParse(membershipCookieValue, out int userId);
            if (userId == 0)
                return false;
            _user = _managerRepository.UsersRepository.GetUser(userId);
            return _user != null;
        }

        public Users? GetUser(int userId)
            => _managerRepository.UsersRepository.GetUser(userId);

        public PagedList<Users> GetUsers(UsersFilter filter)
            => _managerRepository.UsersRepository.GetUsers(filter);

        public ICookieProvider CookieProvider
            => _cookieProvider ??= new global::BizicoSoft.Solution.Web.Cookie.CookieProvider();

        public Users? Users => _user;
    }
}
