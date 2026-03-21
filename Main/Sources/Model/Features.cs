using System;
using System.Collections.Generic;

namespace Model
{
	public class Features : Entity
	{
		public string Name { get; set; }

		public string Value { get; set; }

		public virtual IList<Items> Items { get; set; }

		public DateTime CreateDate { get; set; }
	}
}