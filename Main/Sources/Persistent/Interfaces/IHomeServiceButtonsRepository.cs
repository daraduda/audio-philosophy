using System.Collections.Generic;
using Model;

namespace Persistent.Interfaces
{
    public interface IHomeServiceButtonsRepository : IRepository<HomeServiceButtons>
    {
        IList<HomeServiceButtons> GetHomeServiceButtons();

        HomeServiceButtons GetHomeServiceButton(int id);
    }
}
