using System;
using System.Collections.Generic;
using Model.Translation;

namespace Model
{
	public class Category : Entity
	{
		public virtual IList<CategoryTranslations> Translations { get; set; }

		public virtual IList<Items> Items { get; set; }

		public string ImagePath { get; set; }

		public bool IsShowCategory { get; set; }

		public DateTime CreateDate { get; set; }
	}
}
