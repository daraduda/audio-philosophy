namespace Model.Translation
{
    public class CategoryTranslations : Entity
	{
		public virtual Category Category { get; set; }

        public virtual string LanguageCode { get; set; }

        public string Name { get; set; }

	    public string Html { get; set; }

        public string ShortHtml()
		{
			if (Html.Length > 150)
				return $"{Html.Substring(0, 150)} ...";

			return Html;
		} 
	}
}