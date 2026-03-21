using System.ComponentModel.DataAnnotations;

namespace Model
{
	public class Language : Entity
	{
		[Key]
		public string Code { get; set; }

		public string Name { get; set; }
	}
}