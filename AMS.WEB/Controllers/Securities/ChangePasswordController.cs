using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AMS.WEB.Controllers.Securities
{
    public class ChangePasswordController : Controller
    {
        // GET: ChangePassword
        //[Route(Name = "ResetPassword")]
        public ActionResult ResetPassword()
        {
            return View();
        }
    }
}