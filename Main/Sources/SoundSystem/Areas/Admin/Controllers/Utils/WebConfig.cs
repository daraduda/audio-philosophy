using System.Collections.Specialized;
using System.Web.Configuration;

namespace Admin.Controllers.Utils {
	public class WebConfig {
		#region private variable
		private static readonly int _pageSize = 10;
		private static readonly string _fileUploadPath = "";
		private static readonly string _fileUploadPhisicalPath = "";
		private static readonly string _hostName = "";

		#endregion

		static WebConfig() {
			NameValueCollection appSettings = WebConfigurationManager.AppSettings;

			foreach (string key in appSettings.AllKeys) {
				string value = appSettings[key];

				switch (key) {
					case "PageSize":
						int.TryParse(value, out _pageSize);
						break;
					case "FileUploadPhisicalPath":
						_fileUploadPhisicalPath = value;
						break;
					case "FileUploadPath":
						_fileUploadPath = value;
						break;
					case "HostName":
						_hostName = value;
						break;
				}
			}
		}


		#region public property

		public static int PageSize {
			get { return _pageSize; }
		}

		public static string FileUploadPhisicalPath {
			get { return _fileUploadPhisicalPath; }
		}

		public static string FileUploadPath {
			get { return _fileUploadPath; }
		}

		public static string HostName {
			get { return _hostName; }
		}

		#endregion
	}
}