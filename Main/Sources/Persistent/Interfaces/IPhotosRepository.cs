using System.Collections.Generic;
using Model;

namespace Persistent.Interfaces
{
	public interface IPhotosRepository : IRepository<Photos>
	{
		IList<Photos> GetPhotos();

	    Photos GetPhotos(int id);
	}
}