using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Model;
using Persistent.Interfaces;
using BizicoSoft.Core.Paging;
using Model.Filters;

namespace Persistent
{
	public class FeaturesRepository : BaseRepository<Features>, IFeaturesRepository
    {
		public FeaturesRepository(DbContext dataContext) : base(dataContext)
		{

		}

        public IList<Features> GetFeatures()
        {
            return _dbSet.Include(f => f.Items).ToList();
        }

        public Features GetFeatures(int id)
        {
            return _dbSet.Include(f => f.Items).SingleOrDefault(f => f.Id == id);
        }
    }
}