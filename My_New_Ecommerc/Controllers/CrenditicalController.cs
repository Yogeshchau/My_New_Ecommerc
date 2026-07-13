using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Mvc;
using My_New_Ecommerc.Models;
using My_New_Ecommerc.DataBaseWork;


namespace My_New_Ecommerc.Controllers
{
    public class CrenditicalController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Login()
        {
            ViewBag.Usertype = "Admin";
            return View();
        }
        [HttpGet]
        public ActionResult UserLogin()
        {
            ViewBag.UserType = "User";
            return View("Login");
        }
        [HttpPost]

        public ActionResult Login(Login data)
        {
            if (data != null)
            {
                var username = data.UserName;
                var password = data.Password;

                var AdminId = new AdminPannalDBWork().AdminLogin(username, password);

                if (AdminId != 0)
                {
                    Session["AdminId"] = AdminId;
                    FormsAuthentication.SetAuthCookie(username, false);

                    // Pass a success message
                    TempData["LoginSuccess"] = "Login successful!";
                    return RedirectToAction("Index", "AdminPannal");
                }


            }

            return View();
        }

        //  Admin or User dono ke liye login hai
        [HttpPost]
        public ActionResult UserLogin(Login data)
        {
            if (data != null)
            {
                var username = data.UserName;
                var password = data.Password;
                var userId = new UserpannalDataBaseWork().UserLogin(username, password);
                if (userId != 0)
                {
                    Session["UserLogin"] = userId;
                    //  return RedirectToAction("Index", "Home");
                }
                if (data.RoleId == 2)
                {
                    FormsAuthentication.SetAuthCookie(data.UserName, data.RememberMe);
                    TempData["LoginSuccessfully"] = "Login Successfully";
                    return RedirectToAction("Index", "Home");
                }

                else if (data.RoleId == 1)
                {
                    FormsAuthentication.SetAuthCookie(data.UserName, data.RememberMe);
                    TempData["LoginSuccessfully"] = "Login Successfully";
                    return RedirectToAction("Index", "AdminPannal");
                }


            }

            return View("Login");
        }

        public ActionResult AdminLogout()
        {

            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home");
        }
        public ActionResult UserLogout()
        {
            Session["UserLogin"] = null;
            Session["CartCount"] = null;
            return RedirectToAction("UserLogin", "Crenditical");
        }



    }
}
