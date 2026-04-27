using machine_test_04.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace machine_test_04.Controllers
{
    public class HomeController : Controller
    {
        datalayer dl = new datalayer();

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult savedata(usermodel data)
        {
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@username",data.username),
                new SqlParameter("@dob",data.dob),
                new SqlParameter("@mobile",data.mobile),
                new SqlParameter("@gender",data.gender),
                new SqlParameter("@email",data.email),
                new SqlParameter("@pwd",Service.GeneratePassword()), 
            };

            int res = dl.DML("sp_insertdata", param);
            if (res > 0)
            {
                return Content("<script>alert('Record Saved');location.href='/home/index/';</script>");
            }
            else
            {
                return Content("<script>alert('Failed');location.href='/home/index/';</script>");
            }

            //return View();
        }
            [HttpPost]
            public JsonResult SendOtp(ContactRequest request)
            {
                if ((request == null))
                {
                    return Json(new { success = false, message = "Provide mobile or email." });
                }

                var key = !string.IsNullOrWhiteSpace(request.Mobile) ? request.Mobile.Trim() : request.Email.Trim();
                var otp = Service.GenerateOtp(key);

            
                return Json(new { success = true, message = "OTP sent.", debugOtp = otp });
            }

            [HttpPost]
            public JsonResult VerifyOtp(VerifyRequest request)
            {
                if (request == null)
                {
                    return Json(new { success = false, message = "Missing data." });
                }

                var key = !string.IsNullOrWhiteSpace(request.Mobile) ? request.Mobile.Trim() : request.Email.Trim();
                var ok = Service.VerifyOtp(key, request.Otp.Trim());

                return Json(new { success = ok, message = ok ? "OTP verified." : "Invalid or expired OTP." });
            }


        [HttpPost]
        public JsonResult genpwd(usermodel request)
        {
            if ((request == null))
            {
                return Json(new { success = false, message = "....." });
            }

            var key = !string.IsNullOrWhiteSpace(request.password) ? request.password.Trim() : null;
            var password = Service.GeneratePassword();


            return Json(new { success = true, message = "Password generated.", debugPassword = password });
        }

        public ActionResult login()
        {
            return View();
        }


        [HttpPost]
        public ActionResult login(usermodel data)
        {
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@email",data.email),
                new SqlParameter("@pwd",data.password),
            };

            DataTable dt=dl.selectalldata("sp_logindata", param);
            if(dt.Rows.Count > 0)
            {
                Session["Email"] = data.email;
                return Content("<script>alert('Login Success');location.href='/home/Contact/';</script>");
            }
            else
            {
                return Content("<script>alert('Login Failed');location.href='/home/login/';</script>");
            }
            //return View();
        }


        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            string email = Convert.ToString(Session["Email"]);
            if (string.IsNullOrWhiteSpace(email))
            {
                return RedirectToAction("login");
            }
            ViewBag.email = email;
            return View();
        }


        [HttpPost]
        public ActionResult uploaddocument(usermodel data)
        {
            var files = Request.Files;
            if (files == null || files.Count == 0)
            {
                return Content("<script>alert('No file selected');location.href='/home/contact/';</script>");
            }

            var savedPaths = new System.Collections.Generic.List<string>();
            long totalSize = 0;

            try
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    if (file == null || file.ContentLength == 0)

                    if (file.ContentLength>0)
                    {
                        foreach (var p in savedPaths)
                        {
                            if (System.IO.File.Exists(p)) System.IO.File.Delete(p);
                        }
                    }

                    var savePath = System.IO.Path.Combine(Server.MapPath("~/Content/documents"), file.FileName);

                   
                    var dir = System.IO.Path.GetDirectoryName(savePath);
                    if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
        
                    file.SaveAs(savePath);
                    savedPaths.Add(savePath);
                    totalSize += file.ContentLength;
                }

                SqlParameter[] param = new SqlParameter[]   
                {
                     new SqlParameter("@email", data.email),
                     new SqlParameter("@documentfile", string.Join(",", savedPaths)),
                     new SqlParameter("@board", string.Join(",", data.board)),
                     new SqlParameter("@mark", string.Join(",", data.marks)),
                     new SqlParameter("@obtained", string.Join(",", data.obtained)),
                     new SqlParameter("@percentage", string.Join(",", data.percent )),
                     new SqlParameter("@filesize", (int)totalSize)
                };

                dl.DML("sp_insertdoc", param);
                    return Content("<script>alert('File uploaded successfully');location.href='/home/contact/';</script>");
            }
            catch (Exception)
            { 
                  return Content("<script>alert('Error uploading files');location.href='/home/contact/';</script>");
            }
        }


        
    }
}