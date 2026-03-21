using System;
using Model.Properties;

namespace Model
{
	public class SocialButtons : Entity
	{
		public bool IsActive { get; set; }

		public string Name { get; set; }

		public string InnerHtml { get; set; }

		public byte Order { get; set; }

		public DateTime CreateDate { get; set; }

		public string CreateDateToString()
		{
			return CreateDate.ToShortDateString();
		}

		public string StatusToString()
		{
			if (IsActive)
				return ModelResources.Active;

			return ModelResources.NotActive;
		}

		public ModelEnums.StatusActiveEnum ActiveEnum {
			get {
				if (IsActive)
					return ModelEnums.StatusActiveEnum.Active;

				return ModelEnums.StatusActiveEnum.NotActive;
			}
		}
	}
}
