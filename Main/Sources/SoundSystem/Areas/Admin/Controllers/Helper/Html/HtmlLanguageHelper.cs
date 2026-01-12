using System;
using System.Text;
using System.Threading;
using System.Web.Mvc;

namespace Admin.Controllers.Helpers.Html
{
	public static class HtmlLanguageHelper
	{
		public static MvcHtmlString Language(this HtmlHelper helper)
		{
			StringBuilder sb = new StringBuilder();
			sb.Append("<div id=\"language-content\">");
			sb.Append("<div class=\"f12 fArial\">");
			sb.Append("<span><a id='russian' href=\"javascript:selectLanguage('ru');\">Russian</a> | <a id='english' href=\"javascript:selectLanguage('en');\">English</a> | <a id='germany' href=\"javascript:selectLanguage('de');\">Germany</a></span>");
			sb.Append($"<input id=\"SelectLanguageHiddenId\" name=\"SelectLanguageHidden\" type=\"hidden\" value=\"{Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName}\" />");
			sb.Append("</div>");
			sb.Append("</div");
			sb.Append("<div style=\"clear:both;\"></div>");

			return MvcHtmlString.Create(sb.ToString());
		}
	}
}