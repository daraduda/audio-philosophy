using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Model;
using Persistent.Interfaces;

namespace Persistent
{
    public class HomeServiceButtonsRepository : BaseRepository<HomeServiceButtons>, IHomeServiceButtonsRepository
    {
        public HomeServiceButtonsRepository(DbContext dataContext) : base(dataContext)
        {
        }

        public IList<HomeServiceButtons> GetHomeServiceButtons()
        {
            return _dbSet.OrderBy(b => b.Order).ToList();
        }

        public HomeServiceButtons GetHomeServiceButton(int id)
        {
            return _dbSet.SingleOrDefault(b => b.Id == id);
        }
    }
}
