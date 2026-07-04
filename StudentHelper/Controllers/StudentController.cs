using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using StudentHelper.Models;
using System.IO; 


namespace StudentHelper.Controllers
{
    public class StudentController : Controller
    {
        mysiteEntities db = new mysiteEntities();
        public ActionResult MyLibrary()
        {
            if (Session["UserID"] == null)
            {
                TempData["message"] = "يجب تسجيل الدخول اولا";
                return RedirectToAction("login", "Welcome");
            }
            int currentUserId = (int)(Session["UserID"]);
            
            var mylist = db.users.Include(f => f.Files.Select(u => u.Cours)).FirstOrDefault(f=>f.id == currentUserId);
            
            return View(mylist.Files.ToList());
        }
        [HttpPost]
        public JsonResult AddToLibrary(int id)
        {
            
            if (Session["UserID"] == null)
            {
                return Json(new { success = false, message = "يجب تسجيل الدخول أولاً" });
            }

            int userid = (int)Session["UserID"];
            var currentUser = db.users.Include("Files").FirstOrDefault(u => u.id == userid);
            var fileToAdd = db.Files.FirstOrDefault(f => f.Id == id);

            if (currentUser != null && fileToAdd != null)
            {
                
                if (!currentUser.Files.Any(f => f.Id == id))
                {
                    currentUser.Files.Add(fileToAdd);
                    db.SaveChanges();
                   
                    return Json(new { success = true, message = "تمت إضافة الملف لمكتبتك بنجاح" });
                }
                else
                {
                   
                    return Json(new { success = false, message = "الملف موجود مسبقاً في مكتبتك" });
                }
            }

            return Json(new { success = false, message = "حدث خطأ أثناء محاولة إضافة الملف" });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult deletfromlibrary(int id)
        {
            if (Session["UserID"] == null)
            {
                return Json(new { success = false, message = "يجب تسجيل الدخول أولاً" });
            }
            int userid = (int)(Session["UserID"]);

            var currentUser = db.users.Include(f => f.Files).FirstOrDefault(f => f.id == userid);

            var fileToremove = db.Files.FirstOrDefault(f => f.Id == id);

            if (currentUser != null && fileToremove != null)
            {
                if (currentUser.Files.Any(f => f.Id == id))
                {
                    currentUser.Files.Remove(fileToremove);
                    db.SaveChanges();
                    return Json(new { success = true, message = "تمت ازالة الملف من المكتبة" });
                    
                }
                else
                {
                    return Json(new { success = false, message = "حدث خطأ " });
                }
            }
            return Json(new { success = false, message = "حدث خطأ " });
        }



       

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult ApplyToJoin(string CV)
        {
            if (Session["UserID"] == null)
            {
                return Json(new { success = false, message = "يجب تسجيل الدخول اولا!" });
            }

            int currentuser = (int)Session["UserID"];
            var alreadyApplied = db.requests.Any(r => r.userid == currentuser && r.status == "Pending");

            if (alreadyApplied)
            {
                return Json(new { success = false, message = "لديك طلب قيد المراجعة بالفعل" });
            }

            var req = new request
            {
                userid = currentuser,
                cv = CV,
                status = "Pending",
                createdat = DateTime.Now
            };

            db.requests.Add(req);
            db.SaveChanges();


            return Json(new { success = true, message = "تم أرسال طلبك بنجاح" });
           
        }


        public ActionResult CreateIssue()
        {
            if (Session["UserID"] == null) return RedirectToAction("login", "Welcome");
            return View();
        }

        [HttpPost]
        public ActionResult CreateIssue(string issueText, HttpPostedFileBase fileMorfq)
        {
            if (Session["UserID"] == null) return RedirectToAction("login", "welcome");

            string savedFileName = null;

            // التأكد من أن الطالب قام برفع ملف بالفعل وأن حجمه ليس صفراً
            if (fileMorfq != null && fileMorfq.ContentLength > 0)
            {
                try
                {
                    // إنشاء اسم فريد للملف لمنع التكرار 
                    string uniqueId = Guid.NewGuid().ToString();
                    string actualFileName = Path.GetFileName(fileMorfq.FileName);
                    savedFileName = uniqueId + "_" + actualFileName;

                    // تحديد مسار حفظ الملف في مجلد Uploads بداخل مشروع
                    string folderPath = Server.MapPath("~/Uploads/");

                    
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string fullPath = Path.Combine(folderPath, savedFileName);

                    // حفظ الملف الفعلي على الهارد ديسك الخاص بالسيرفر
                    fileMorfq.SaveAs(fullPath);
                }
                catch (Exception ex)
                {
                    // في حال حدوث خطأ أثناء الرفع يمكنك تسجيله هنا
                    ModelState.AddModelError("", "حدث خطأ أثناء رفع الملف: " + ex.Message);
                }
            }

            // إنشاء كائن المشكلة الجديد وتعبئته
            var newIssue = new Issue
            {
                issueText = issueText,
                userID = (int)Session["UserID"],
                CreatedAt = DateTime.Now,
                attachedFile = savedFileName 
            };

            db.Issues.Add(newIssue);
            db.SaveChanges();

            return RedirectToAction("MyIssues", "Student");
        }
        public ActionResult MyIssues()
        {
            if (Session["UserID"] == null)
            {

                return RedirectToAction("login", "welcome");
            }
            int currentId = (int)Session["UserID"];

            var myIssues = db.Issues.Where(i => i.userID == currentId).OrderBy(i => i.CreatedAt).ToList();

            return View(myIssues);
        }

    }
}