using System;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Properties;

namespace Model
{
	public class Users	: Entity
	{
		[NotMapped]
		public string Name { get; set; }

		[NotMapped]
		public string SurName { get; set; }

		[NotMapped]
		public string CompanyName { get; set; }

		[NotMapped]
		public string Email { get; set; }

		[NotMapped]
		public string Phone { get; set; }

		[NotMapped]
		public string Post { get; set; }

		[NotMapped]
		public string Industry { get; set; }

		[NotMapped]
		public string Country { get; set; }

		[NotMapped]
		public string Region { get; set; }

		public string Login { get; set; }

		public string Password { get; set; }

		public bool IsActive { get; set; }

		public DateTime CreateDate { get; set; }

		public string GetPasswordStars()
		{
			string password = "";

			for (int i = 0; i < Password.Length; i++)
				password += "*";

			return password;
		}

		public string StatusToString()
		{
			if (IsActive)
				return ModelResources.UserActive;

			return ModelResources.UserInactive;
		}
	}
}
