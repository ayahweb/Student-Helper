
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Configuration;
using System.Text.RegularExpressions;

namespace StudentHelper.Controllers
{
    public class AIController : Controller
    {
        

        private static readonly HttpClient client = new HttpClient();

        // بحفظ البيانات الي اجت من كود الجافاسكريبت
        public class ChatMessageInput
        {
            public string prompt { get; set; }
            public string fileData { get; set; }
            public string mimeType { get; set; }
        }

        // كلاس لتخزين المحادثة المفتوحة
        public class ChatHistoryMessage
        {
            public string role { get; set; }
            public List<object> parts { get; set; }
        }

        [HttpPost]
        public async Task<JsonResult> GetAnswer(ChatMessageInput input)
        {
            try
            {
                // بتحقق من البيانات
                if (input == null ||
                    (string.IsNullOrWhiteSpace(input.prompt)
                    && string.IsNullOrEmpty(input.fileData)))
                {
                    return Json(new
                    {
                        success = false,
                        answer = "السؤال فارغ."
                    });
                }

                
                string apiKey = ConfigurationManager.AppSettings["GeminiApiKey"];

                var url =
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

                // بجيب الرسائل الي قبل ع شكل ليست
                var history =
                    Session["ChatHistory"] as List<ChatHistoryMessage>;

                if (history == null)
                {
                    history = new List<ChatHistoryMessage>();
                }

                // الرسالة الحالية ع شكل اجزاء
                var partsList = new List<object>();

                // بنضيف هاذ النص مع كل رسالة زي امر للذكاء للتحسين الرد
                if (!string.IsNullOrWhiteSpace(input.prompt))
                {
                    partsList.Add(new
                    {
                        text =
                        $"أجب بشكل مختصر وواضح ومنظم مثل الذكاء الاصطناعي الاحترافي :\n{input.prompt}"
                    });
                }
                //هون اذا بعت صورة لحال بدون اي امر فتلقائيا الذكاء يشرح الصورة
                else if (!string.IsNullOrEmpty(input.fileData))
                {
                    partsList.Add(new
                    {
                        text = "اشرح هذه الصورة بشكل مختصر."
                    });
                }

                // إضافة الصورة
                if (!string.IsNullOrEmpty(input.fileData)
                    && !string.IsNullOrEmpty(input.mimeType))
                {
                    string base64Data = input.fileData;

                    // حذف data:image/png;base64,
                    if (base64Data.Contains(","))
                    {
                        base64Data = base64Data.Split(',')[1];
                    }

                    partsList.Add(new
                    {
                        inline_data = new
                        {
                            mime_type = input.mimeType,
                            data = base64Data
                        }
                    });
                }

                // نضيف رسالة الطالب للمحادثة
                history.Add(new ChatHistoryMessage
                {
                    role = "user",
                    parts = partsList
                });

                // نتكأكد انو المحادثة ما تصير طويلة وكبيرة عشان لا يصير مشاكل
                if (history.Count > 20)
                {
                    history = history
                        .Skip(history.Count - 20)
                        .ToList();
                }

                // جسم الطلب الي راح ينرسل بالمفتاح للرابط
                var body = new
                {
                    contents = history
                };

                // تحويل جسم الطلب لكائن JSON 
                var json = JsonConvert.SerializeObject(body);

                var content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"
                );

                // إرسال الطلب
                var response =
                    await client.PostAsync(url, content);

                var responseString =
                    await response.Content.ReadAsStringAsync();

                // فشل الطلب
                if (!response.IsSuccessStatusCode)
                {
                    return Json(new
                    {
                        success = false,
                        answer =
                        "حدث خطأ أثناء الاتصال بالذكاء الاصطناعي."
                    });
                }

                // قراءة الرد
                dynamic result =
                    JsonConvert.DeserializeObject(responseString);

                string aiText =
                    result.candidates[0].content.parts[0].text;

                // تنظيف رد الذكاء من هاي العلامات عشان يطلع مرتب ومفهوم
                aiText = Regex.Replace(
                    aiText,
                    @"\*\*(.*?)\*\*",
                    "$1"
                );

                // حفظ رد الذكاء بالمحادثة
                history.Add(new ChatHistoryMessage
                {
                    role = "model",
                    parts = new List<object>
                    {
                        new
                        {
                            text = aiText
                        }
                    }
                });

                // تحديث الـ Session
                Session["ChatHistory"] = history;

                return Json(new
                {
                    success = true,
                    answer = aiText.Trim()
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    answer = ex.Message
                });
            }
        }

       
        public JsonResult ClearChat()
        {
            Session["ChatHistory"] = null;

            return Json(new
            {
                success = true
            },
            JsonRequestBehavior.AllowGet);
        }
    }
}

