using FlashSchoolWebSite.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin;
using Owin;
[assembly: OwinStartupAttribute(typeof(FlashSchoolWebSite.Startup))]
namespace FlashSchoolWebSite
{
    public partial class Startup
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            CreateDefaultRolesAndUsers();
        }
        public void CreateDefaultRolesAndUsers()
        {
            //try{db.Database.ExecuteSqlCommand(DBQuerys.studying_year_Inserted_Trigger);}
            //catch (System.Exception){}

            try{ db.Database.ExecuteSqlCommand(DBQuerys.insert_student_Proc);}
            catch (System.Exception) { }

            try { db.Database.ExecuteSqlCommand(DBQuerys.select_student_info_Proc);}
            catch (System.Exception) { }

            try { db.Database.ExecuteSqlCommand(DBQuerys.update_student_Proc); }
            catch (System.Exception) { }

            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(db));
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
            IdentityRole role;
            if (!roleManager.RoleExists("مدير"))
            {
                role = new IdentityRole();
                role.Name = "مدير";
                roleManager.Create(role);
                var user = new ApplicationUser();
                user.UserName = "Maher";
                user.Email = "maheralyamany4@gmail.com";
                user.UserType = "مدير";
                var check = userManager.Create(user, "maher123");
                if (check.Succeeded)
                {
                    userManager.AddToRole(user.Id, "مدير");
                }
            }
            if (!roleManager.RoleExists("مدخل بيانات"))
            {
                role = new IdentityRole();
                role.Name = "مدخل بيانات";
                roleManager.Create(role);
                var user = new ApplicationUser();
                user.UserName = "Mohammed";
                user.Email = "Mohammedalyamany4@gmail.com";
                user.UserType = "مدخل بيانات";
                var check = userManager.Create(user, "Mohammed123");
                if (check.Succeeded)
                {
                    userManager.AddToRole(user.Id, "مدخل بيانات");
                }
            }
            if (!roleManager.RoleExists("استاذ"))
            {
                role = new IdentityRole();
                role.Name = "استاذ";
                roleManager.Create(role);
            }
            if (!roleManager.RoleExists("طالب"))
            {
                role = new IdentityRole();
                role.Name = "طالب";
                roleManager.Create(role);
            }
            if (!roleManager.RoleExists("ولي أمر"))
            {
                role = new IdentityRole();
                role.Name = "ولي أمر";
                roleManager.Create(role);
            }
        }
    }
}
