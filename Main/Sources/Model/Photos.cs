using System;
using System.Collections.Generic;

namespace Model
{
	public class Photos : Entity
	{
		public string FileName { get; set; }

		public string Description { get; set; }

		public bool IsMain { get; set; }

		public virtual IList<Items> Items { get; set; }

		public DateTime CreateDate { get; set; }
	}
}