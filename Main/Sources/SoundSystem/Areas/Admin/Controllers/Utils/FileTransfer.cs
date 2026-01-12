using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Admin.Controllers.Utils;
using BizicoSoft.Solution.Web.Logger;
using Model.Helper;
using WebGrease.Css.ImageAssemblyAnalysis;

namespace SoundSystem.Areas.Admin.Controllers.Utils
{
	public static class FileTransfer
	{
	    public const string ImagesDirectoryFull = "\\Content\\Uploads\\Sites\\images\\items\\booster\\";
        public const string ImagesDirectoryCategoryFull = "\\Content\\Uploads\\Sites\\images\\categories\\";
        public const string ImageDefaultCategory = "\\Content\\Uploads\\Sites\\images\\categories\\Defaults.jpeg";
        public const string ImagesDirectoryCategoryPath = "Sites\\images\\categories";
        public const string ImagesDirectoryPath = "Sites\\images\\items\\booster";


        private static readonly IList<UploadFileInfo> _uploadFileInfos = new List<UploadFileInfo>();

		#region Directory

		public static DirectoryInfo[] GetDirectoryInfos()
		{
			string path = HttpContext.Current.Server.MapPath(WebConfig.FileUploadPath);
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			DirectoryInfo[] directories = directoryInfo.GetDirectories();

			return directories;
		}

		public static string[] GetDirectories()
		{
			string path = HttpContext.Current.Server.MapPath(WebConfig.FileUploadPath);
			string[] directories = Directory.GetDirectories(path);

			return directories;
		}

		public static DirectoryInfo GetDirectoryInfo(string path)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);

			return directoryInfo;
		}

		public static bool CreateDirectory(string name)
		{
			try
			{
				string path = HttpContext.Current.Server.MapPath(WebConfig.FileUploadPath) + name;

				Directory.CreateDirectory(path);
			}
			catch (Exception e)
			{
				LoggerManager.LogFile.Error(string.Format("Error create directory Name: {0}.", name), e);
				LoggerManager.LogEmail.Error(string.Format("Error create directory Name: {0}.", name), e);

				return false;
			}

			return true;
		}

		#endregion

		#region Files

		public static FileInfo GetFileInfo(string fileName)
		{
			FileInfo fileInfo = new FileInfo(fileName);

			return fileInfo;
		}

		#endregion

		public static bool DeleteFolder(string path)
		{
			try
			{
				string fullPath = HttpContext.Current.Server.MapPath(WebConfig.FileUploadPath) + path;

				DirectoryInfo directoryInfo = new DirectoryInfo(fullPath);

				if (directoryInfo.Exists)
					directoryInfo.Delete();

				return true;
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("FileTransfer. Action - DeleteFolder", exception);
				LoggerManager.LogEmail.Error("FileTransfer. Action - DeleteFolder", exception);

				return false;
			}
		}

		public static bool DeleteFile(string fileName)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(fileName);

				if (fileInfo.Exists)
					fileInfo.Delete();

				return true;
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("FileTransfer. Action - Delete", exception);
				LoggerManager.LogEmail.Error("FileTransfer. Action - Delete", exception);

				return false;
			}
		}

		public static void Upload(HttpRequestBase request, string directory)
		{
			foreach (string fileName in request.Files)
			{
				HttpPostedFileBase file = request.Files[fileName];

				if (file != null && file.ContentLength > 0)
				{
					try
					{
						string path = HttpContext.Current.Server.MapPath(WebConfig.FileUploadPath) +  directory;
						string uploadFullPath = Path.Combine(path + "\\", file.FileName);

						file.SaveAs(uploadFullPath);

						_uploadFileInfos.Add(new UploadFileInfo {
																	RequestFileName = fileName,
																	Directory = directory,
																	FileName = file.FileName,
																	FullFilePath = uploadFullPath
																});
					}
					catch (Exception exception)
					{
						LoggerManager.LogFile.Error("FileTransfer. Action - Upload", exception);
						LoggerManager.LogEmail.Error("FileTransfer. Action - Upload", exception);
					}
				}
			}
		}

		public static IList<UploadFileInfo> GetUplaodFileInfos()
		{
			return _uploadFileInfos;
		}

	    public static Byte[] StreamToByteArray(Stream stream)
	    {
	        Byte[] array = null;
	        if (stream != null)
	        {
	            array = new Byte[stream.Length];
	            stream.Position = 0;
	            stream.Read(array, 0, (int)stream.Length);
	            stream.Position = 0;
	        }
	        return array;
	    }
    }
}
