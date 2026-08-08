using System;
using System.Collections.Generic;
using System.IO;
using Admin.Controllers.Utils;
using BizicoSoft.Solution.Web.Logger;
using Microsoft.AspNetCore.Http;
using Model.Helper;
using SoundSystem.Infrastructure;

namespace SoundSystem.Areas.Admin.Controllers.Utils
{
    public static class FileTransfer
    {
        public const string ImagesDirectoryFull = "/Content/Uploads/Sites/images/items/booster/";
        public const string ImagesDirectoryCategoryFull = "/Content/Uploads/Sites/images/categories/";
        public const string ImageDefaultCategory = "/Content/Uploads/Sites/images/categories/Defaults.jpeg";
        public const string ImagesDirectoryCategoryPath = "Sites/images/categories";
        public const string ImagesDirectoryPath = "Sites/images/items/booster";

        private static readonly IList<UploadFileInfo> _uploadFileInfos = new List<UploadFileInfo>();

        private static string MapPath(string virtualPath)
        {
            var env = ServiceLocator.WebHostEnvironment;
            if (env == null) return virtualPath;
            var relative = virtualPath.TrimStart('~').TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            return Path.Combine(env.ContentRootPath, relative);
        }

        #region Directory

        public static DirectoryInfo[] GetDirectoryInfos()
        {
            string path = MapPath(WebConfig.FileUploadPath);
            var directoryInfo = new DirectoryInfo(path);
            return directoryInfo.GetDirectories();
        }

        public static string[] GetDirectories()
        {
            string path = MapPath(WebConfig.FileUploadPath);
            return Directory.GetDirectories(path);
        }

        public static DirectoryInfo GetDirectoryInfo(string path)
            => new DirectoryInfo(path);

        public static bool CreateDirectory(string name)
        {
            try
            {
                string path = MapPath(WebConfig.FileUploadPath) + name;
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
            => new FileInfo(fileName);

        #endregion

        public static bool DeleteFolder(string path)
        {
            try
            {
                string fullPath = MapPath(WebConfig.FileUploadPath) + path;
                var directoryInfo = new DirectoryInfo(fullPath);
                if (directoryInfo.Exists)
                    directoryInfo.Delete(recursive: true);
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
                var fileInfo = new FileInfo(fileName);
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

        public static bool RenameFile(string fullPath, string newName)
        {
            try
            {
                var fileInfo = new FileInfo(fullPath);
                if (!fileInfo.Exists) return false;
                var newPath = Path.Combine(fileInfo.Directory!.FullName, newName);
                File.Move(fullPath, newPath);
                return true;
            }
            catch (Exception exception)
            {
                LoggerManager.LogFile.Error("FileTransfer. Action - RenameFile", exception);
                LoggerManager.LogEmail.Error("FileTransfer. Action - RenameFile", exception);
                return false;
            }
        }

        public static bool RenameDirectory(string dirName, string newDirName)
        {
            try
            {
                string basePath = MapPath(WebConfig.FileUploadPath);
                string oldPath = Path.Combine(basePath, dirName);
                string newPath = Path.Combine(basePath, newDirName);
                Directory.Move(oldPath, newPath);
                return true;
            }
            catch (Exception exception)
            {
                LoggerManager.LogFile.Error("FileTransfer. Action - RenameDirectory", exception);
                LoggerManager.LogEmail.Error("FileTransfer. Action - RenameDirectory", exception);
                return false;
            }
        }

        public static void Upload(HttpRequest request, string directory)
        {
            _uploadFileInfos.Clear();
            foreach (var file in request.Form.Files)
            {
                if (file != null && file.Length > 0)
                {
                    try
                    {
                        string path = MapPath(WebConfig.FileUploadPath) + directory;
                        Directory.CreateDirectory(path);
                        string uploadFullPath = Path.Combine(path + Path.DirectorySeparatorChar.ToString(), file.FileName);

                        using (var stream = File.Create(uploadFullPath))
                        {
                            file.CopyTo(stream);
                        }

                        _uploadFileInfos.Add(new UploadFileInfo
                        {
                            RequestFileName = file.Name,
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
            => _uploadFileInfos;

        public static byte[] StreamToByteArray(Stream stream)
        {
            byte[]? array = null;
            if (stream != null)
            {
                array = new byte[stream.Length];
                stream.Position = 0;
                stream.Read(array, 0, (int)stream.Length);
                stream.Position = 0;
            }
            return array ?? Array.Empty<byte>();
        }
    }
}
