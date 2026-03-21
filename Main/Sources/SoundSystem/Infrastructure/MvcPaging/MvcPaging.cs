using System.Text;
using BizicoSoft.Core.Paging;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BizicoSoft.Solution.Web.MvcPaging
{
    public enum PageIndexBoxType { DropDownList, TextBox }

    public class PagerOptions
    {
        public string PageIndexParameterName { get; set; } = "page";
        public bool AutoHide { get; set; } = true;
        public string CurrentPagerItemWrapperFormatString { get; set; } = "<span>{0}</span>";
        public string CssClass { get; set; } = "";
        public string FirstPageText { get; set; } = "<<";
        public string PrevPageText { get; set; } = "<";
        public string NextPageText { get; set; } = ">";
        public string LastPageText { get; set; } = ">>";
        public bool ShowPageIndexBox { get; set; } = false;
        public PageIndexBoxType PageIndexBoxType { get; set; } = PageIndexBoxType.DropDownList;
        public bool ShowGoButton { get; set; } = false;
        public string PageIndexBoxWrapperFormatString { get; set; } = "Go to page: {0}";
    }

    public static class HtmlHelperPagerExtensions
    {
        public static IHtmlContent Pager<T>(this IHtmlHelper helper, PagedList<T> model, PagerOptions options)
        {
            if (model == null || (options.AutoHide && model.TotalPageCount <= 1))
                return HtmlString.Empty;

            string baseUrl = helper.ViewContext.HttpContext.Request.Path.Value ?? "/";
            var sb = new StringBuilder();
            sb.Append("<div class=\"pager\">");

            if (model.CurrentPageIndex > 0)
            {
                sb.Append(PageLink(baseUrl, options.PageIndexParameterName, 0, options.FirstPageText, options.CssClass));
                sb.Append(PageLink(baseUrl, options.PageIndexParameterName, model.CurrentPageIndex - 1, options.PrevPageText, options.CssClass));
            }
            else
            {
                sb.Append("<span>" + options.FirstPageText + "</span>");
                sb.Append("<span>" + options.PrevPageText + "</span>");
            }

            for (int i = 0; i < model.TotalPageCount; i++)
            {
                if (i == model.CurrentPageIndex)
                    sb.Append(string.Format(options.CurrentPagerItemWrapperFormatString, i + 1));
                else
                    sb.Append(PageLink(baseUrl, options.PageIndexParameterName, i, (i + 1).ToString(), options.CssClass));
            }

            if (model.CurrentPageIndex < model.TotalPageCount - 1)
            {
                sb.Append(PageLink(baseUrl, options.PageIndexParameterName, model.CurrentPageIndex + 1, options.NextPageText, options.CssClass));
                sb.Append(PageLink(baseUrl, options.PageIndexParameterName, model.TotalPageCount - 1, options.LastPageText, options.CssClass));
            }
            else
            {
                sb.Append("<span>" + options.NextPageText + "</span>");
                sb.Append("<span>" + options.LastPageText + "</span>");
            }

            sb.Append("</div>");
            return new HtmlString(sb.ToString());
        }

        private static string PageLink(string baseUrl, string paramName, int page, string text, string cssClass)
            => "<a href=\"" + baseUrl + "?" + paramName + "=" + (page + 1) + "\" class=\"" + cssClass + "\">" + text + "</a>";
    }
}
