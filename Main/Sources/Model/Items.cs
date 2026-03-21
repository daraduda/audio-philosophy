using System;
using System.Collections.Generic;

namespace Model
{
	public class Items : Entity
	{
		public string Name { get; set; }

		public string Description { get; set; }

		public string TechnologyDescription { get; set; }

		public int? CategoryId { get; set; }

		public Version Version { get; set; }

		public Series Series { get; set; }

		public DateTime CreateDate { get; set; }

		public DateTime UpdateDate { get; set; }

		public virtual Category Category { get; set; }

		public virtual IList<Features> Features { get; set; }

		public virtual IList<Photos> Photos { get; set; }

		public virtual IList<Videos> Videos { get; set; }

		public virtual IList<Files> Files { get; set; }
	}
}