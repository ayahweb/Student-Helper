using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StudentHelper.Models;


namespace StudentHelper.Controllers
{
    public class AdminController : Controller
    {
        mysiteEntities db = new mysiteEntities();
        // GET: admin
        public ActionResult ManageRequests()
        {
            var pendingRequests = db.requests
                            .Where(r => r.status == "Pending")
                            .ToList();


            return View(pendingRequests);
        }

        [HttpPost]
        public ActionResult ApproveRequests(int id)
        {
            if (Session["UserID"] == null)
            {
                
                return RedirectToAction("login", "Welcome");
            }
            var req = db.requests.Find(id);
            if (req != null)
            {
                req.status = "Approved";
                var user = db.users.Find(req.userid);
                if (user != null)
                {
                    user.role = "معلم مساعد";
                }

                db.SaveChanges();
            }

            return RedirectToAction("ManageRequests");
        }


        public ActionResult PendingIssues()
        {
            if (Session["UserID"] == null) return RedirectToAction("login", "Welcome");

            int currentid = (int)Session["UserID"];
            var allIssues = db.Issues
                .Where(i => !i.Replies.Any(r => r.userid == currentid))
                .OrderByDescending(i => i.CreatedAt).ToList();
            return View(allIssues);
        }

        [HttpPost]
        public ActionResult AddReply(int issueID, string content)
        {
            if (Session["UserID"] == null) return RedirectToAction("login", "welcome");

            var newReplay = new Reply
            {
                issueID = issueID,
                content = content,
                userid = (int)Session["UserID"],
                CreatedAt = DateTime.Now
            };

            db.Replies.Add(newReplay);
            db.SaveChanges();

            return RedirectToAction("PendingIssues");
        }

        
        public JsonResult deletfile(int id)
        {
            var file = db.Files.FirstOrDefault(s => s.Id == id);
            
           if(file != null)
            {
                string fullPath = Request.MapPath("~" + file.path);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }

                db.Files.Remove(file);
                db.SaveChanges();
            }
                
            

            return Json(new { success = true, message = "تم حذف الملف !" }, JsonRequestBehavior.AllowGet);

        }



        public ActionResult AddCourse()
        {
            var courses = db.Courses.ToList();
            return View(courses);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult AddCourse(string courseName, string courseCode)
        {
            if (Session["UserID"] == null) {
                return Json(new { success = false, message = "يجب تسجيل الدخول اولا!" });
            }
            if (string.IsNullOrEmpty(courseName))
    {
        return Json(new { success = false, message = "الرجاء إدخال اسم المساق!" });
    }

    if (string.IsNullOrEmpty(courseCode))
    {
        return Json(new { success = false, message = "الرجاء إدخال رمز المساق!" });
    }

   
    courseName = courseName.Trim();
    courseCode = courseCode.Trim();

    try
    {
       
        bool isCourseExist = db.Courses.Any(c => c.course_num == courseCode || c.course_name == courseName);

        if (isCourseExist)
        {
           
            return Json(new { success = false, message = "هذا المساق (الاسم أو الرمز) مدرج مسبقاً في النظام!" });
        }

       
        var newCourse = new Cours
        {
            course_name = courseName,
            course_num = courseCode
        };

       
        db.Courses.Add(newCourse);
        db.SaveChanges();

       
        return Json(new { success = true, message = "تم إضافة المساق بنجاح!" });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = "حدث خطأ أثناء الحفظ: " + ex.Message });
    }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCourse(int id, string courseName, string courseCode)
        {
            if (Session["UserID"] == null)
            {
                return Json(new { success = false, message = "يجب تسجيل الدخول اولا!" });
            }
           
            var course = db.Courses.FirstOrDefault(c => c.Id == id);

            if (course != null)
            {
               
                course.course_name = courseName;
                course.course_num = courseCode;

               
                db.SaveChanges();

                
                return Json(new { success = true, message = "تم تحديث بيانات المساق بنجاح!" });
            }

            return Json(new { success = false, message = "عذراً، لم يتم العثور على المساق المطلوبة." });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCourse(int id)
        {
             if (Session["UserID"] == null) {
                return Json(new { success = false, message = "يجب تسجيل الدخول اولا!" });
            }
           
            var course = db.Courses.FirstOrDefault(c => c.Id == id);

            if (course != null)
            {
               
                db.Courses.Remove(course);

               
                db.SaveChanges();

              
                return Json(new { success = true, message = "تم حذف المساق من النظام بنجاح." });
            }

            return Json(new { success = false, message = "المساق غير موجود أو تم حذفه مسبقاً." });
        }


    }
}