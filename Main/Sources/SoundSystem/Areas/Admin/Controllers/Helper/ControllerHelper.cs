using System.Collections.Generic;
using Admin.Controllers.Utils;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using Model.Properties;

namespace SoundSystem.Areas.Admin.Controllers.Helper
{
    public class ControllerHelper
    {
        public static IList<SelectListItem> GetStatusEnum(ModelEnums.StatusEnum statusEnum)
        {
            IList<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Text = ModelResources.Review, Value = ((byte)ModelEnums.StatusEnum.Review).ToString(), Selected = statusEnum == ModelEnums.StatusEnum.Review });
            items.Add(new SelectListItem { Text = ModelResources.Publish, Value = ((byte)ModelEnums.StatusEnum.Publish).ToString(), Selected = statusEnum == ModelEnums.StatusEnum.Publish });
            items.Add(new SelectListItem { Text = ModelResources.Archive, Value = ((byte)ModelEnums.StatusEnum.Archive).ToString(), Selected = statusEnum == ModelEnums.StatusEnum.Archive });
            items.Add(new SelectListItem { Text = ModelResources.Delete, Value = ((byte)ModelEnums.StatusEnum.Delete).ToString(), Selected = statusEnum == ModelEnums.StatusEnum.Delete });
            return items;
        }

        public static IList<SelectListItem> GetSections(IList<Navigations> navigations)
        {
            IList<SelectListItem> items = new List<SelectListItem>();
            foreach (var navigation in navigations)
                items.Add(new SelectListItem { Text = navigation.Partition.ToString(), Value = navigation.Id.ToString() });
            return items;
        }

        public static IList<SelectListItem> GetSubSections(IList<Navigations> navigations, ModelEnums.PartitionEnum partitionEnum)
        {
            IList<SelectListItem> items = new List<SelectListItem>();
            foreach (var navigation in navigations)
            {
                if (navigation.Partition == partitionEnum)
                {
                    foreach (var translation in navigation.Translations)
                        items.Add(new SelectListItem { Text = translation.Level1, Value = navigation.Id.ToString() });
                }
            }
            return items;
        }

        public static string GetHomeServiceButtonImagePath(string fileName)
        {
            return WebConfig.FileUploadPath + ModelEnums.FilesTypeEnum.HomeServiceButtons.ToString().ToLower() + "/" + fileName;
        }

        public static IList<SelectListItem> GetStatusActiveEnum(ModelEnums.StatusActiveEnum statusActiveEnum)
        {
            IList<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Text = ModelResources.NotActive, Value = ((byte)ModelEnums.StatusActiveEnum.NotActive).ToString(), Selected = statusActiveEnum == ModelEnums.StatusActiveEnum.NotActive });
            items.Add(new SelectListItem { Text = ModelResources.Active, Value = ((byte)ModelEnums.StatusActiveEnum.Active).ToString(), Selected = statusActiveEnum == ModelEnums.StatusActiveEnum.Active });
            return items;
        }

        public static IList<SelectListItem> GetFileTypeEnum(ModelEnums.FilesTypeEnum filesTypeEnum)
        {
            IList<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Text = ModelResources.None, Value = ((byte)ModelEnums.FilesTypeEnum.None).ToString(), Selected = filesTypeEnum == ModelEnums.FilesTypeEnum.None });
            items.Add(new SelectListItem { Text = ModelEnums.FilesTypeEnum.HomeSlider.ToString(), Value = ((byte)ModelEnums.FilesTypeEnum.HomeSlider).ToString(), Selected = filesTypeEnum == ModelEnums.FilesTypeEnum.HomeSlider });
            items.Add(new SelectListItem { Text = ModelEnums.FilesTypeEnum.Other.ToString(), Value = ((byte)ModelEnums.FilesTypeEnum.Other).ToString(), Selected = filesTypeEnum == ModelEnums.FilesTypeEnum.Other });
            items.Add(new SelectListItem { Text = ModelEnums.FilesTypeEnum.HomeServiceButtons.ToString(), Value = ((byte)ModelEnums.FilesTypeEnum.HomeServiceButtons).ToString(), Selected = filesTypeEnum == ModelEnums.FilesTypeEnum.HomeServiceButtons });
            return items;
        }

        public static IList<SelectListItem> GetLanguages()
        {
            IList<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Text = "Germany", Value = "de-DE" });
            items.Add(new SelectListItem { Text = "English", Value = "en-EN" });
            items.Add(new SelectListItem { Text = "Russian", Value = "ru-RU" });
            items.Add(new SelectListItem { Text = "Ukraine", Value = "uk-UA" });
            return items;
        }
    }
}
