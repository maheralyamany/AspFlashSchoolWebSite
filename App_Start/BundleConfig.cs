using System.Web;
using System.Web.Optimization;
namespace FlashSchoolWebSite
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));
            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));
            bundles.Add(new ScriptBundle("~/bundles/imgsize").Include(
                        "~/Scripts/jquery.validate*"));
            bundles.Add(new ScriptBundle("~/bundles/sidebarcss").Include(
                       "~/Content/sidebar-nav.min.css"));
            bundles.Add(new ScriptBundle("~/bundles/sidebarjs").Include(
                       "~/Content/sidebar-nav.min.js"));
            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));
            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));
            bundles.Add(new ScriptBundle("~/bundles/jqueryui").Include(
                      "~/Scripts/jquery-ui-{version}.js"));
            bundles.Add(new StyleBundle("~/Content/css").Include(
                "~/Content/bootstrap.css",
                     "~/Content/bootstrap.min.css",
                      "~/Content/IconsStyle.css",
                      "~/Content/zocial.css",
                      "~/Content/style.css"
                      ));
            bundles.Add(new StyleBundle("~/Content/themesui").Include(
                       "~/Content/themes/base/jquery.ui.all.css",
                       "~/Content/themes/base/demos.css"));
        }
    }
}
