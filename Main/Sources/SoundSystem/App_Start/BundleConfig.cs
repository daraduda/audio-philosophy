using System.Web.Optimization;

namespace SoundSystem
{
	public class BundleConfig
	{
		public static void RegisterBundles(BundleCollection bundles)
		{
			bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
						"~/content/scripts/jquery-{version}.js",
						"~/content/scripts/sites/common.js",
						"~/content/scripts/sites/jquery.seourl.min.js"));

			bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
						"~/content/scripts/modernizr-*"));

			bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
						"~/content/scripts/bootstrap.js",
						"~/content/scripts/respond.js"));

			bundles.Add(new StyleBundle("~/Content/css").Include(
						"~/content/css/bootstrap.css",
						"~/content/css/site.css",
						"~/content/css/navigation/component.css",
						"~/content/css/navigation/demo.css",
						"~/content/css/navigation/normalize.css"));

			bundles.Add(new StyleBundle("~/Content/css/landing").Include(
						"~/content/css/bootstrap.css",
						"~/content/css/landing.css"));
		}
	}
}
