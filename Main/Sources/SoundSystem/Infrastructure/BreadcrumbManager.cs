using System.Collections.Generic;

namespace BizicoSoft.Core.Managers.Breadcrumb
{
    public class Breadcrumb
    {
        public string Url { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Level { get; set; }
    }

    public interface IBreadcrumbManager
    {
        Breadcrumb[] PushBreadcrumb(string url, string title, int level);
        List<Breadcrumb> Breadcrumbs { get; }
    }

    public class BreadcrumbManager : IBreadcrumbManager
    {
        private readonly List<Breadcrumb> _breadcrumbs;

        public BreadcrumbManager(List<Breadcrumb>? existing = null)
        {
            _breadcrumbs = existing ?? new List<Breadcrumb>();
        }

        public List<Breadcrumb> Breadcrumbs => _breadcrumbs;

        public Breadcrumb[] PushBreadcrumb(string url, string title, int level)
        {
            _breadcrumbs.RemoveAll(b => b.Level >= level);
            _breadcrumbs.Add(new Breadcrumb { Url = url, Title = title, Level = level });
            return _breadcrumbs.ToArray();
        }
    }
}
