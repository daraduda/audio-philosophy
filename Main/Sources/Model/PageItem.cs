namespace Model
{
	public class PageItem : Entity
	{
		public int ContentId { get; set; }

		public string ControllerName { get; set; }

		public string ActionName { get; set; }
		
		public string FriendlyUrl { get; set; }
	}
}