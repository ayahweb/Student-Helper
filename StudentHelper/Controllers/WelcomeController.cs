using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StudentHelper.Models;

namespace StudentHelper.Controllers
{
    public class WelcomeController : Controller
    {
        mysiteEntities db = new mysiteEntities();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult login(string username , string userpassword)
        {
            var ChickUser = db.users.FirstOrDefault(u => u.user_name == username && u.password == userpassword);

            if(ChickUser != null)
            {
                Session["UserID"] = ChickUser.id;
                Session["UserName"] = ChickUser.user_name;
                Session["userRole"] = ChickUser.role;
                TempData["message"] = "مرحبا بعودتك";
                return RedirectToAction("home","Home");
            }


            TempData["message"] = "اسم المستخدم أو كلمة المرور غير صحيح";

            return View();
        }



        public ActionResult signup()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult signup(string username , string useremail , string userpassword)
        {
            var newuser = new user
            {
                user_name = username,
                email = useremail,
                password = userpassword,
                role = "طالب"
            };

            db.users.Add(newuser);
            db.SaveChanges();


            TempData["message"] = "تم إنشاء الحساب بنجاح"; 
            return RedirectToAction("login");
        }


        public ActionResult logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("login", "Welcome");
        }

    }
}