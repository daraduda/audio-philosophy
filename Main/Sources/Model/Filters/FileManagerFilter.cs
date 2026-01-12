using System;
using System.Globalization;
using System.IO;

using BizicoSoft.Core.Paging;

namespace Model.Filters
{
	public class FileManagerFilter
	{
		public FileManagerFilter()
		{
			Year = DateTime.Now.Year;
		}

		public Files File { get; set; }

		public ModelEnums.FilesTypeEnum FilesTypeEnum { get; set; }

		public ModelEnums.PartialTypeEnum PartialTypeTypeEnum { get; set; }

		public DirectoryInfo[] DirectoryInfos { get; set; }

		public DirectoryInfo DirectoryInfo { get; set; }

		public string[] Directories { get; set; }

		public FileInfo[] FileInfos { get; set; }

		public string[] FilesName { get; set; }

		public PagedList<Files> Files { get; set; }

		public int TotalItemCount { get; set; }

		public int TotalPageCount { get; set; }

		public int CurrentPageIndex { get; set; }

		public int Year { get; set; }

		public int PageNumber { get; set; }

		public int PageSize { get; set; }

		public CultureInfo CultureInfo { get; set; }
	}
}