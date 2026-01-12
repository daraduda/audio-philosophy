using System.Text;
using System.Web.Mvc;
using SoundSystem.Areas.Admin.Common;

namespace SoundSystem.Areas.Admin.Controllers.Helper.Html
{
	public static class HtmlMessagesHelper
	{
		public static MvcHtmlString Messages(this HtmlHelper helper)
		{
			if (helper.ViewContext.TempData != null && helper.ViewContext.TempData.ContainsKey(Constants.ConstMessages))
			{
				StringBuilder sb = new StringBuilder();
				sb.Append("<div id=\"message\">");

				if (helper.ViewContext.TempData[Constants.ConstIsError] != null) {
					sb.Append("<div class=\"error f14 fArial fBold\">");
					sb.Append(helper.ViewContext.TempData.Peek(Constants.ConstMessages));
					sb.Append("</div>");
				}
				else
				{
					sb.Append("<div class=\"success f14 fArial fBold\">");
					sb.Append(helper.ViewContext.TempData.Peek(Constants.ConstMessages));
					sb.Append("</div>");
				}

				sb.Append("</div>");

				helper.ViewContext.TempData.Clear();

				return MvcHtmlString.Create(sb.ToString());
			}

			return MvcHtmlString.Empty;
		}
	}
}