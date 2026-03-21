using System;
using System.Collections.Generic;

namespace BizicoSoft.Core.Paging
{
    public class PagedList<T> : List<T>
    {
        public int TotalItemCount { get; }
        public int CurrentPageIndex { get; }
        public int TotalPageCount { get; }

        public PagedList(IEnumerable<T> source, int pageIndex, int pageSize, int totalItemCount)
        {
            if (source != null)
                AddRange(source);

            TotalItemCount = totalItemCount;
            CurrentPageIndex = pageIndex;
            TotalPageCount = pageSize > 0 ? (int)Math.Ceiling(totalItemCount / (double)pageSize) : 0;
        }
    }
}
