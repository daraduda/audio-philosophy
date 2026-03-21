namespace Model
{
	public class ItemsFeatures : Entity
	{
		public virtual Items Items { get; set; }

		public virtual Features Features { get; set; }
	}
}