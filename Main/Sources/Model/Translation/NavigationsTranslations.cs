namespace Model.Translation
{
	public class NavigationsTranslations : Entity
	{
		public virtual Navigations Navigations { get; set; }

		public string LanguageCode { get; set; }

		public string Level1 { get; set; }

		public string Level2 { get; set; }

		public string UrlCode { get; set; }

		public bool IsActive { get; set; }

		public int ParentId { get; set; }

		public int LevelOrder { get; set; }

		public string CustomUrl { get; set; } 
	}
}