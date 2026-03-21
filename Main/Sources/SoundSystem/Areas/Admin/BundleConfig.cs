using System.Web.Optimization;

namespace SoundSystem.Areas.Admin
{
	internal static partial class BundleConfig
	{
		internal static void RegisterBundles(BundleCollection bundles)
		{
			bundles.Add(new ScriptBundle("~/bundles/admin-modernizr").Include(
				"~/areas/admin/content/scripts/helper/modernizr.js"
			));

			bundles.Add(new ScriptBundle("~/bundles/site-admin-userlayout-scripts").Include(
				"~/areas/admin/content/scripts/jquery/jquery.min.js",
				"~/areas/admin/content/scripts/common/sites.js"
			));

			bundles.Add(new ScriptBundle("~/bundles/site-admin-default-scripts").Include(
				"~/areas/admin/content/scripts/jquery/jquery.min.js",
				"~/areas/admin/content/scripts/jquery/jqueryui.min.js",
				"~/areas/admin/content/scripts/common/sites.js"
			));

			bundles.Add(new ScriptBundle("~/bundles/site-admin-default-logon-scripts").Include(
				"~/areas/admin/content/scripts/jquery/jquery.min.js"
			));

			bundles.Add(new ScriptBundle("~/bundles/site-admin-logon-scripts").Include(
				"~/areas/admin/content/scripts/jquery/jquery.validate.min.js",
				"~/areas/admin/content/scripts/common/validation.js"
			));

			bundles.Add(new ScriptBundle("~/bundles/site-admin-edit-scripts").Include(
				"~/areas/admin/content/scripts/jquery/jquery.validate.min.js",
				"~/areas/admin/content/scripts/jquery/additional-methods.min.js",
				"~/areas/admin/content/scripts/jquery/jquery.selectBox.min.js",
				"~/areas/admin/content/scripts/common/validation.js",
				"~/areas/admin/content/scripts/common/tiny_mce/tiny_mce.js",
				"~/areas/admin/content/scripts/helper/tiny_mce.js",
				"~/areas/admin/content/scripts/jquery/jquery.ui.datepicker-ru.min.js"
			));

			bundles.Add(new ScriptBundle("~/bundles/site-admin-dashboard-scripts").Include(
				"~/areas/admin/content/scripts/helper/moment.js",
				"~/areas/admin/content/scripts/helper/sammy.js",
				"~/areas/admin/content/scripts/pages/pages.dashboard.js"
			));

			bundles.Add(new StyleBundle("~/areas/admin/content/css/site-admin-default-styles").Include(
				"~/areas/admin/content/css/base.css"
			));

			bundles.Add(new StyleBundle("~/areas/admin/content/css/site-admin-master").Include(
				"~/areas/admin/content/css/main.css",
				"~/areas/admin/content/css/jquery/jquery.selectBox.css",
				"~/areas/admin/content/css/jquery/ui-lightness/jquery-ui-1.10.4.min.css"
			));
		}
	}
}