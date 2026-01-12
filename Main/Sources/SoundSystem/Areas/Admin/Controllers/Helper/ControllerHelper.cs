using System.Collections.Generic;
using System.Web.Mvc;
using Admin.Controllers.Utils;
using Model;
using Model.Properties;

namespace SoundSystem.Areas.Admin.Controllers.Helper
{
	public class ControllerHelper
	{
		public static IList<SelectListItem> GetStatusEnum(ModelEnums.StatusEnum statusEnum)
		{
			IList<SelectListItem> items = new List<SelectListItem>();

			SelectListItem reviewItem = new SelectListItem
			{
				Text = ModelResources.Review,
				Value = ((byte) ModelEnums.StatusEnum.Review).ToString(),
				Selected = statusEnum == ModelEnums.StatusEnum.Review
			};
			items.Add(reviewItem);


			SelectListItem publishItem = new SelectListItem
			{
				Text = ModelResources.Publish,
				Value = ((byte) ModelEnums.StatusEnum.Publish).ToString(),
				Selected = statusEnum == ModelEnums.StatusEnum.Publish
			};
			items.Add(publishItem);

			SelectListItem archiveItem = new SelectListItem
			{
				Text = ModelResources.Archive,
				Value = ((byte) ModelEnums.StatusEnum.Archive).ToString(),
				Selected = statusEnum == ModelEnums.StatusEnum.Archive
			};
			items.Add(archiveItem);

			SelectListItem deleteItem = new SelectListItem();
			deleteItem.Text = ModelResources.Delete;
			deleteItem.Value = ((byte) ModelEnums.StatusEnum.Delete).ToString();
			deleteItem.Selected = statusEnum == ModelEnums.StatusEnum.Delete;
			items.Add(deleteItem);

			return items;
		}

		public static IList<SelectListItem> GetSections(IList<Navigations> navigations)
		{
			IList<SelectListItem> items = new List<SelectListItem>();

			foreach (var navigation in navigations)
			{
				SelectListItem item = new SelectListItem();
				item.Text = navigation.Partition.ToString();
				item.Value = navigation.Id.ToString();
				items.Add(item);
			}

			return items;
		}

		public static IList<SelectListItem> GetSubSections(IList<Navigations> navigations, ModelEnums.PartitionEnum partitionEnum)
		{
			IList<SelectListItem> items = new List<SelectListItem>();

			foreach(var navigation in navigations)
			{
				if(navigation.Partition == partitionEnum)
				{
					foreach(var translation in navigation.Translations)
					{
						SelectListItem item = new SelectListItem();
						item.Text = translation.Level1;
						item.Value = navigation.Id.ToString();
						items.Add(item);
					}
				}
			}

			return items;
		}

		//public static string GetUploadedFilePath(Files file) {
		//	return WebConfig.HostName + WebConfig.FileUploadPath + file.Type.ToString().ToLower() + "/" + file.FileName;
		//}

		public static string GetHomeServiceButtonImagePath(string fileName) {
			return WebConfig.FileUploadPath + ModelEnums.FilesTypeEnum.HomeServiceButtons.ToString().ToLower() + "/" + fileName;
		}

		public static IList<SelectListItem> GetStatusActiveEnum(ModelEnums.StatusActiveEnum statusActiveEnum) {
			IList<SelectListItem> items = new List<SelectListItem>();

			SelectListItem activeItem = new SelectListItem();
			activeItem.Text = ModelResources.NotActive;
			activeItem.Value = ((byte) ModelEnums.StatusActiveEnum.NotActive).ToString();
			activeItem.Selected = statusActiveEnum == ModelEnums.StatusActiveEnum.NotActive;
			items.Add(activeItem);

			SelectListItem notActiveItem = new SelectListItem();
			notActiveItem.Text = ModelResources.Active;
			notActiveItem.Value = ((byte) ModelEnums.StatusActiveEnum.Active).ToString();
			notActiveItem.Selected = statusActiveEnum == ModelEnums.StatusActiveEnum.Active;
			items.Add(notActiveItem);

			return items;
		}

		public static IList<SelectListItem> GetFileTypeEnum(ModelEnums.FilesTypeEnum filesTypeEnum) {
			IList<SelectListItem> items = new List<SelectListItem>();

			SelectListItem none = new SelectListItem();
			none.Text = ModelResources.None;
			none.Value = ((byte) ModelEnums.FilesTypeEnum.None).ToString();
			none.Selected = filesTypeEnum == ModelEnums.FilesTypeEnum.None;
			items.Add(none);

			SelectListItem homeSlider = new SelectListItem();
			homeSlider.Text = ModelEnums.FilesTypeEnum.HomeSlider.ToString();
			homeSlider.Value = ((byte) ModelEnums.FilesTypeEnum.HomeSlider).ToString();
			homeSlider.Selected = filesTypeEnum == ModelEnums.FilesTypeEnum.HomeSlider;
			items.Add(homeSlider);

			SelectListItem other = new SelectListItem();
			other.Text = ModelEnums.FilesTypeEnum.Other.ToString();
			other.Value = ((byte)ModelEnums.FilesTypeEnum.Other).ToString();
			other.Selected = filesTypeEnum == ModelEnums.FilesTypeEnum.Other;
			items.Add(other);

			SelectListItem homeServiceButtons = new SelectListItem();
			homeServiceButtons.Text = ModelEnums.FilesTypeEnum.HomeServiceButtons.ToString();
			homeServiceButtons.Value = ((byte)ModelEnums.FilesTypeEnum.HomeServiceButtons).ToString();
			homeServiceButtons.Selected = filesTypeEnum == ModelEnums.FilesTypeEnum.HomeServiceButtons;
			items.Add(homeServiceButtons);

			return items;
		}

	    public static IList<SelectListItem> GetLanguages()
	    {
	        IList<Language> languages = new List<Language>();
            IList<SelectListItem> items = new List<SelectListItem>();

            //TODO: move to DB
	        Language languagDe = new Language();
	        languagDe.Name = "Germany";
	        languagDe.Code = "de-DE";
	        languages.Add(languagDe);

            Language languageEn = new Language();
	        languageEn.Name = "English";
	        languageEn.Code = "en-EN";
	        languages.Add(languageEn);

            Language languageRu = new Language();
	        languageRu.Name = "Russian";
	        languageRu.Code = "ru-RU";
	        languages.Add(languageRu);

            Language languagUa = new Language();
	        languagUa.Name = "Ukraine";
	        languagUa.Code = "uk-UA";
	        languages.Add(languagUa);

            foreach (var language in languages)
	        {
	            SelectListItem item = new SelectListItem();
                item.Text = language.Name;
	            item.Value = language.Code;
	            items.Add(item);
            }

            return items;
	    }
    }
}