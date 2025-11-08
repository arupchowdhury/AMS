using AMS.DATA.API;
using AMS.DATA.Query;
using AMS.DATA.Securities;
using AMS.DATA.Settings;
using AMS.MANAGER.API;
using AMS.MANAGER.Securities;
using AMS.MANAGER.Settings;
using AMS.MODEL.API.HRMS;
using AMS.MODEL.Securities.AMS.MODEL.Securities;
using AMS.MODEL.Settings;
using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AMS.WEB.Controllers.Securities
{
    public class FormAuthorizationController : Controller
    {
        private readonly IHRMS hRMS;
        private readonly IFormSettings settings;
        private readonly IUserAuthorization authorization;
        public FormAuthorizationController()
        {
            hRMS = new HRMS();
            settings = new FormSettings();
            authorization = new UserAuthorizationManager();
        }
        public ActionResult EmployeeList()
        {
            return View();
        }
        [HttpGet]
       // [Route("/FormAuthorization/FormAuth/id")]
        public ActionResult FormAuth(string id)
        {
            ViewBag.empid = id;
            return View();
        }
        [HttpPost]
        public JsonResult FormAuth(List<UsersAction> usersActions, string usercode)
        {
            try
            {
                foreach (var user in usersActions)
                {
                    user.UserCode = usercode;
                    if (user.Id == null || user.Id == 0)
                    {
                        user.AddedBy = ((ViewEmployee)Session["Employee"]).ID;
                        user.AddedDate = DateTime.Now;
                    }
                    else
                    {
                        user.UpdateBy = ((ViewEmployee)Session["Employee"]).ID;
                        user.UpdatedDate = DateTime.Now;
                    }
                }
                var status = authorization.UpdateAuthoraization(usersActions);
                if (status == false)
                {
                    throw new Exception("Anonymas error");

                }
                return Json(0);
            }
            catch (Exception ex)
            {

                return Json("Message: " + ex.Message + " \nStackTrace:" + ex.StackTrace);
            }
        }
        #region Get
        public JsonResult GetEmployeeList()
        {
            try
            {
                var emplist=hRMS.EmployeeList();
                return Json(emplist);
            }
            catch (Exception ex)
            {
                return Json(ex);                
            }
        }     

        public JsonResult GetDeptWiseForm(string empid)
        {
            try
            {
                var empobj = hRMS.EmployeeList().FirstOrDefault(e => e.EmployeeId == empid);
                var deptobj=hRMS.DeptList().FirstOrDefault(e=>e.DeptName==empobj.Dept);
                var viewformlist = settings.GetDeotWiseFormList(QuerySettings.Query_deptwiaseformView(deptobj.DeptId));

                

                var list = (from dept in hRMS.DeptList()
                            join form in viewformlist on dept.DeptId equals form.DeptId
                            select new { form.Id, form.DeptId, dept.DeptName, form.FormId, form.FormName }).ToList();

                return Json(list);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public JsonResult GetFormActionAuth(Int64 formid, Int64 deptid, string usercode)
        {
            try
            {
                var result=authorization.UsersActions(formid,deptid,usercode);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(ex);                
            }
        }
        #endregion
    }
}