using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Model;
using Persistent.Interfaces;
using BizicoSoft.Core.Paging;
using Model.Filters;

namespace Persistent
{
    public class PhotosRepository : BaseRepository<Photos>, IPhotosRepository
    {
        public PhotosRepository(DbContext dataContext) : base(dataContext)
        {

        }

        public IList<Photos> GetPhotos()
        {
            return _dbSet.Include(f => f.Items).ToList();
        }

        public Photos GetPhotos(int id)
        {
            return _dbSet.Include(f => f.Items).SingleOrDefault(f => f.Id == id);
        }
    }
}