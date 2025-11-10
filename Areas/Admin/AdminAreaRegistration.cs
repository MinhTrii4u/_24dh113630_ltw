using System.Web.Mvc;

namespace _24dh113630_LTW.Areas.Admin
{
    public class AdminAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Admin";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Admin_default",
                "Admin/{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                // THÊM DÒNG NÀY ĐỂ FIX LỖI
                namespaces: new[] { "_24dh113630_LTW.Areas.Admin.Controllers" }
            );
        }
    }
}