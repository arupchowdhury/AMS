using AMS.DATA.Securities;
using AMS.MANAGER.Securities;
using AMS.MODEL.Securities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AMS.WEB.Controllers.Securities
{
    public class LogInController : Controller
    {
        private readonly IUser user;
        public LogInController()
        {
            user = new User();
        }
        public ActionResult LogIn()
        {
            return View();
        }
        [HttpPost]
        public ActionResult LogIn_POST(Registration model)
        {
            try
            {
                var employee=user.CheckUser(model.CardCode,model.Password);
                Session["Employee"]=employee;
                return RedirectToAction("Home", "Home");
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = JsonConvert.SerializeObject(ex.Message + " - " + $"{ex.StackTrace}");
                return RedirectToAction("LogIn");
            }
        }
    }
}