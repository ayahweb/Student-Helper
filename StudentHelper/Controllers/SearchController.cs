using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StudentHelper.Models;


namespace StudentHelper.Controllers
{
    public class SearchController : Controller
    {
        mysiteEntities db = new mysiteEntities();
        // GET: Search
        public ActionResult search()
        {
            var recentFiles = db.Files.Include("Cours")
                .OrderByDescending(f => f.uploadAt)
                .Take(4)
                .ToList();
           
            
            return View(recentFiles);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult search(string code)
        {

            return RedirectToAction("searchResults", new { code = code });
        }
        [HttpGet]
        public JsonResult Getsuggestions(string term)
        {
            var sugg = db.Courses
                .Where(c => c.course_name.StartsWith(term) || c.course_num.StartsWith(term))
                .Select(c => new { label = c.course_name, value = c.course_name })
                .Take(8).ToList();


            return Json(sugg, JsonRequestBehavior.AllowGet);
        }


        public ActionResult searchResults(string code, string type)
        {
            
            var course = db.Courses.FirstOrDefault(
                 c => c.course_name == code || c.course_num == code);

            if (course == null)
            {
                TempData["message"] = "غير متوفر";
                return View();
            }
            var files = db.Files.Where(f => f.course_id == course.Id);

            if (!string.IsNullOrEmpty(type) && type != "null")
            {
                files = files.Where(f => f.type == type);
            }

            if (code != null)
            {
                ViewBag.CurrentCode = code;
                ViewBag.SelectedType = type;
                ViewBag.courseName = course.course_name;
                ViewBag.num = course.course_num;
            }
            return View(files.ToList());
        }


    }
}