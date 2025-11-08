using AMS.DATA.Form;
using AMS.DATA.Securities;
using AMS.MANAGER.Form;
using AMS.MANAGER.Securities;
using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AMS.WEB.Controllers.Form
{
    public class AplicantController : Controller
    {
        private readonly IApplicationManager application;
        private readonly IUser user;
        public AplicantController()
        {
            application = new ApplicationManager();
            user = new User();
        }
        public ActionResult FromList()
        {
            var empid = ((ViewEmployee)Session["Employee"]).EmployeeId;
            var deptid = user.UserList().FirstOrDefault(e => e.CardCode == empid).Dept;
            var list = application.Formlist(deptid);
            return View(list);
        }
    }
}