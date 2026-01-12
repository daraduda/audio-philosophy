namespace Model
{
	public class ItemsPhotos : Entity
	{
		public int ItemsId { get; set; }

		public virtual Items Items { get; set; }

		public virtual Photos Photos { get; set; }
	}
}