using System;
using System.Collections.Generic;
using Model.Translation;

namespace Model
{
	public class HtmlContents : Entity
	{
		public virtual IList<HtmlContentsTranslations> Translations { get; set; }

		public string CodeName { get; set; }

		public DateTime CreateDate { get; set; }
	}
}