using System.Text;
using System.Threading;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoundSystem.Infrastructure.Admin;

namespace BizicoSoft.Solution.Web.Helpers.Html
{
    public static class BizicoSoftHtmlHelpers
    {
        public static IHtmlContent Breadcrumb(this IHtmlHelper helper)
        {
            var crumbs = helper.ViewContext.ViewData["breadcrumbs"] as BizicoSoft.Core.Managers.Breadcrumb.Breadcrumb[];
            if (crumbs == null || crumbs.Length == 0) return HtmlString.Empty;
            var sb = new StringBuilder();
            sb.Append("<div id=\"breadcrumb\"><ul>");
            for (int i = 0; i < crumbs.Length; i++)
            {
                var b = crumbs[i];
                bool isLast = i == crumbs.Length - 1;
                sb.Append(isLast || string.IsNullOrEmpty(b.Url)
                    ? "<li>" + System.Net.WebUtility.HtmlEncode(b.Title) + "</li>"
                    : "<li><a href=\"" + b.Url + "\">" + System.Net.WebUtility.HtmlEncode(b.Title) + "</a></li>");
            }
            sb.Append("</ul></div>");
            return new HtmlString(sb.ToString());
        }

        public static IHtmlContent Language(this IHtmlHelper helper)
        {
            var lang = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
            var sb = new StringBuilder();
            sb.Append("<div id=\"language-content\"><div class=\"f12 fArial\"><span>");
            sb.Append("<a href=\"javascript:selectLanguage(" + "\x27ru\x27" + ")\">Russian</a> | ");
            sb.Append("<a href=\"javascript:selectLanguage(" + "\x27en\x27" + ")\">English</a> | ");
            sb.Append("<a href=\"javascript:selectLanguage(" + "\x27de\x27" + ")\">Germany</a>");
            sb.Append("</span><input name=\"SelectLanguageHidden\" type=\"hidden\" value=\"" + lang + "\"/>");
            sb.Append("</div></div><div style=\"clear:both;\"></div>");
            return new HtmlString(sb.ToString());
        }

        public static IHtmlContent Messages(this IHtmlHelper helper)
        {
            if (helper.ViewContext.TempData != null &&
                helper.ViewContext.TempData.ContainsKey(AdminConstants.ConstMessages))
            {
                var sb = new StringBuilder();
                sb.Append("<div id=\"message\">");
                if (helper.ViewContext.TempData[AdminConstants.ConstIsError] != null)
                    sb.Append("<div class=\"error f14 fArial fBold\">" + helper.ViewContext.TempData.Peek(AdminConstants.ConstMessages) + "</div>");
                else
                    sb.Append("<div class=\"success f14 fArial fBold\">" + helper.ViewContext.TempData.Peek(AdminConstants.ConstMessages) + "</div>");
                sb.Append("</div>");
                helper.ViewContext.TempData.Clear();
                return new HtmlString(sb.ToString());
            }
            return HtmlString.Empty;
        }
    }
}
