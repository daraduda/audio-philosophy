namespace Model
{
	public class ModelEnums
	{
		public enum StatusEnum : byte
		{
			None = 0,
			Review = 1,
			Publish = 2,
			Archive = 3,
			Delete = 4
		}

		public enum PartitionEnum : byte
		{
			None = 0,
			CRMSystem = 1,
			GiftCards = 2,
			LoyaltyProgram = 3,
			ProductsAndSolutions = 4,
			OurServices = 5,
			OurCompany = 6,
			OurGoals = 7,
			About = 8,
			News = 9,
			Educations = 10,
			Articles = 11,
			Presentations = 12,
			Categories = 13
		}

		public enum FilesTypeEnum : byte
		{
			None = 0,
			HomeSlider = 1,
			Other = 2,
			HomeServiceButtons = 3
		}

		public enum PartialTypeEnum : byte
		{
			None = 0,
			Directory = 1,
			Files = 2
		}

		public enum StatusActiveEnum : byte
		{
			NotActive = 0,
			Active = 1
		}

		public enum NavigationLevelEnum : byte
		{
			None = 0,
			Parent = 1,
			LevelOne = 2,
			LevelTwo = 3
		}

		public enum RequestFormTypeEnum : byte
		{
			None = 0,
			OrderCallOrPresentation = 1,
			ContactWithCompanyManagement = 2
		}
	}
}