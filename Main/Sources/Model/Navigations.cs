using System;
using System.Collections.Generic;
using Model.Properties;
using Model.Translation;

namespace Model
{
	public class Navigations : Entity
	{
		public ModelEnums.PartitionEnum Partition { get; set; }

		public string Description { get; set; }

		public virtual IList<NavigationsTranslations> Translations { get; set; }

		public DateTime CreateDate { get; set; }

		public string GetPartitionName()
		{
			switch (Partition)
			{
				case ModelEnums.PartitionEnum.News:
					return ModelResources.News;
				case ModelEnums.PartitionEnum.Educations:
					return ModelResources.Educations;
				case ModelEnums.PartitionEnum.Articles:
					return ModelResources.Articles;
				case ModelEnums.PartitionEnum.CRMSystem:
					return ModelResources.CRMSystem;
				case ModelEnums.PartitionEnum.GiftCards:
					return ModelResources.GiftCards;
				case ModelEnums.PartitionEnum.LoyaltyProgram:
					return ModelResources.LoyaltyProgram;
				case ModelEnums.PartitionEnum.ProductsAndSolutions:
					return ModelResources.ProductsAndSolutions;
				case ModelEnums.PartitionEnum.About:
					return ModelResources.About;
				case ModelEnums.PartitionEnum.OurCompany:
					return ModelResources.OurCompany;
				case ModelEnums.PartitionEnum.OurGoals:
					return ModelResources.OurGoals;
				case ModelEnums.PartitionEnum.OurServices:
					return ModelResources.OurServices;
				case ModelEnums.PartitionEnum.Presentations:
					return ModelResources.Presentations;
				case ModelEnums.PartitionEnum.None:
					return ModelResources.None;
				default:
					return ModelResources.NA;
			}
		}

		public string CreateDateToString()
		{
			return CreateDate.ToShortDateString();
		}
	}
}