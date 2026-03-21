using System.Collections.Generic;
using Model;

namespace Persistent.Interfaces
{
	public interface IFeaturesRepository : IRepository<Features>
	{
		IList<Features> GetFeatures();

		Features GetFeatures(int id);
	}
}