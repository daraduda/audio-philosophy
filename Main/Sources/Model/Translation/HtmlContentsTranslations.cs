namespace Model.Translation
{
    public class HtmlContentsTranslations : Entity
	{
		public virtual HtmlContents HtmlContents { get; set; }

        public virtual string LanguageCode { get; set; }

        public string Name { get; set; }

        public string Title { get; set; }

        public string Html { get; set; }

		public string ShortDescription()
		{
			if (Html.Length > 150)
				return $"{Html.Substring(0, 150)} ...";

			return Html;
		} 
	}
}