using System;

using Model.Interfaces;

namespace Model
{
	public class SocialBars : IEntity
	{
		public int Id { get; set; }

		public bool IsActive { get; set; }

		public string Name { get; set; }

		public string InnerHtml { get; set; }

		public DateTime CreateDate { get; set; }

		public string CreateDateToString()
		{
			return CreateDate.ToShortDateString();
		}
	}
}
