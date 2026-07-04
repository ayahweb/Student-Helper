using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StudentHelper.Models;
using System.IO;


namespace StudentHelper.Controllers
{
    public class FileController : Controller
    {
        mysiteEntities db = new mysiteEntities();
        public ActionResult upload()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult upload(string code, string fileType,
           HttpPostedFileBase file)
        {
            if (Session["UserID"] == null)
            {
                return Json(new { success = false, message = "يجب تسجيل الدخول اولا!" });
            }
            var userID = Session["UserID"];
            if (file != null && file.ContentLength > 209715200)
            {
                
                return Json(new { success = false, message = "حجم الملف كبير جدا! الحد الاقصى هة 200ميجابايت." });

            }
            if (file != null && file.ContentLength > 0)
            {
                var course = db.Courses.FirstOrDefault(c => c.course_name.Contains(code) || c.course_num == code);
                if (course == null)
                {
                    
                    return Json(new { success = false, message = "المساق غير موجود تأكد من الأسم او الرقم" });
                }

                string folderpath = Server.MapPath("~/Files/");

                string orgName = Path.GetFileName(file.FileName);
                string uniqName = Guid.NewGuid().ToString() + "_" + orgName;

                string physicalPath = Path.Combine(folderpath, uniqName);
                string pathforDB = "/Files/" + uniqName;

                file.SaveAs(physicalPath);

                var newFile = new StudentHelper.Models.File
                {
                    name = orgName,
                    path = pathforDB,
                    type = fileType,
                    course_id = course.Id ,
                    uploadAt = DateTime.Now,
                    user_id= (int)userID,
                };

                db.Files.Add(newFile);
                db.SaveChanges();
                
                return Json(new { success = true, message = "تم رفع الملف بنجاح !" });
            }
            else
            {
               
                return Json(new { success = false, message = "يرجى اختيار ملف صالج ." });

            }
            
        }

        [HttpGet]
        public JsonResult Getsuggestions(string term)
        {
            var sugg = db.Courses
                          .Where(c => c.course_name.StartsWith(term) || c.course_num.StartsWith(term))
                          .Select(c => new {
                                         id = c.Id, 
                                         label = c.course_name,
                                         value = c.course_name
                                             })
                          .Take(5)
                          .ToList();

            return Json(sugg, JsonRequestBehavior.AllowGet);
        }

        public ActionResult UploadHistory()
        {
           
            if (Session["UserId"] == null)
            {
                return RedirectToAction("login", "Welcome");
            }

            int currentUserId = Convert.ToInt32(Session["UserId"]);

            
            var myFiles = db.Files
                            .Where(f => f.user_id == currentUserId)
                            .OrderByDescending(f => f.uploadAt) 
                            .ToList();

            return View(myFiles);
        }
    }
}