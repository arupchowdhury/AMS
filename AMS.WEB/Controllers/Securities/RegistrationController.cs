using AMS.DATA.API;
using AMS.DATA.Securities;
using AMS.MANAGER.API;
using AMS.MANAGER.Securities;
using AMS.MODEL.API.HRMS;
using AMS.MODEL.Securities;
using AMS.MODEL.ViewModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AMS.WEB.Controllers.Securities
{
    public class RegistrationController : Controller
    {
        private readonly IUser user;
        private readonly IHRMS hRMS;
        private readonly IGeneralAuth auth;
        private readonly ILeftMenuManager leftMenuManager;
        public RegistrationController()
        {
            user=new User();
            hRMS=new HRMS();
            auth=new UserAuthorizationManager();
            leftMenuManager=new LeftMenuManager();
        }
        #region User Section View
        public ActionResult UserRegistration()
        {
            return View();
        }
        public ActionResult UserList()
        {
            return View();
        }
        public ActionResult UpdateUser(string usercode)
        {
            var model = user.UserList().FirstOrDefault(e => e.CardCode == usercode);
            var empmodel = hRMS.EmployeeList().FirstOrDefault(e => e.EmployeeId == usercode);
            var regview = new ViewReg { Registration = model, Employee = empmodel };
            ViewBag.cboUserType = cboUserType();
            return View(regview);
        }
        #endregion

        #region User section POST
        [HttpPost]
        public ActionResult InsertUser(Registration registration)
        {
            try
            {
                Employee employee = hRMS.EmployeeList().FirstOrDefault(e => e.EmployeeId == registration.CardCode);
                if (employee == null)
                {
                    throw new Exception("Employee Code is not valid.");
                }
                Department department = hRMS.DeptList().FirstOrDefault(e => e.DeptName == employee.Dept);
                if (registration == null)
                {
                    throw new ArgumentNullException();
                }
                if (registration.Password != registration.ConfirmPassword)
                {
                    throw new Exception("Password and confirmpassword did not match.");
                }
                registration.CreatedBy = registration.CardCode;
                registration.CreatedDate = DateTime.Now;
                registration.Dept = department.DeptId;

                if (!ModelState.IsValid)
                {
                    throw new Exception();
                }
                var status = user.InsertUser(registration);
                if (status == false)
                {
                    throw new Exception("Insertion fail!");
                }
                return RedirectToAction("LogIn", "LogIn");
            }
            catch (Exception ex)
            {
                TempData["ErrorMsg"] = JsonConvert.SerializeObject(ex.Message + " - " + $"{ex.StackTrace}");//ex.Message+ " - " + $"{ex.StackTrace}";
                //ViewBag.ErrorMsg= ex.Message;
                //Registration/UserRegistration
                return RedirectToAction("UserRegistration");
            }
        }
        [HttpPost]
        public JsonResult UpdateUser(Registration registration)
        {
            try
            {
                registration.UpdatedBy = ((Employee)Session["Employee"]).EmployeeId;
                registration.UpdatedDate = DateTime.Now;
                var res = user.UpdateUser(registration);
                if (res == false)
                {
                    throw new Exception("Update error!");
                }
                return Json(0);
            }
            catch (Exception ex)
            {
                return Json(ex.Message + " - " + ex.StackTrace);
            }
        }
        #endregion

        #region Authorization View
        public ActionResult Authorization(string usercode)
        {
            var userobj = user.UserList().FirstOrDefault(e => e.CardCode == usercode);
            ViewData["usercode"] = userobj.Id;
            return View();
        }
        #endregion

        #region Authorization POST
        [HttpPost]
        public JsonResult Authorization(ActionPermission permission)
        {
            try
            {
                if (permission.SI == null)
                {
                    permission.AddedBy = ((ViewEmployee)Session["Employee"]).ID;
                    permission.AddedDate = DateTime.Now;
                }
                else
                {
                    permission.ModifiedBy = ((ViewEmployee)Session["Employee"]).ID;
                    permission.ModifiedDate = DateTime.Now;
                }
                if (!ModelState.IsValid)
                {
                    throw new Exception("");
                }
                var status = auth.UpdateGenPermission(permission);
                if (status == false)
                {
                    throw new Exception("Update error!");
                }
                return Json(0);
            }
            catch (Exception ex)
            {

                return Json(ex.Message + " - " + ex.StackTrace);
            }
        }
        #endregion
        
        #region User Section Get
        public JsonResult Employee()
        {
            try
            {
                var userlist = user.UserList();
                var employee = (from emp in hRMS.EmployeeList()
                                join item in userlist on emp.EmployeeId equals item.CardCode
                                select emp).ToList();
                return Json(employee);


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private List<SelectListItem> cboUserType()
        {
            var selectListItem = new List<SelectListItem> { new SelectListItem { Value = "", Text = "--Select user type--" } };
            selectListItem.Add(new SelectListItem { Value = "1", Text = "manager" });
            selectListItem.Add(new SelectListItem { Value = "2", Text = "dept. manager" });
            selectListItem.Add(new SelectListItem { Value = "3", Text = "user" });

            return selectListItem;
        }
        public JsonResult GetUserList()
        {
            try
            {
                var employees = user.ActiveEmployees(0);
                return Json(employees);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region General Authorization Get
        public JsonResult PermissionObj(Int64 usercode,Int64 actionid)
        {
            try
            {
                var authobj = auth.GenUserAuthList(usercode).FirstOrDefault(e => e.ActionId == actionid && e.Parent==String.Empty);
                return Json(authobj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public JsonResult MenuStr(Int64 usercode)
        {
            try
            {
                string menu=MenuHtml(usercode);
                return Json(menu);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private string MenuHtml(Int64 usercode)
        {
            try
            {
                var modules = leftMenuManager.GetObject().Modules;
                var menus = auth.GenUserAuthList(usercode);
                string htmLM = "";

                htmLM += "<ul>";

                foreach (var model in modules)
                {
                    htmLM += "<li class='isFolder'>";
                    htmLM += model.DisplayName;
                    htmLM += "<ul>";
                    foreach (var drMen in menus.FindAll(e => e.ModuleId == model.ModuleId))
                    {
                        if (drMen.ActionId == drMen.ParentId)
                        {
                            if (drMen.Parent != "Parent")
                            {

                                htmLM += "<li value=" + drMen.ActionId + ">";
                                htmLM += "<a href='#/" + drMen.ActionId + "' name='" + drMen.ActionId + "' class='linkk'>" +
                                                    drMen.DisplayName + " - " + drMen.Authorize +
                                            "</a>";
                                // htmLM += drMen.DisplayName;                           
                            }
                            else
                            {
                                htmLM += "<li data-uiicon='ui-icon-scissors'>";
                                //htmLM += drMen.DisplayName;  
                                htmLM += "<a href='#/" + drMen.ActionId + "' name='" + drMen.ActionId + "' class='linkk'>" +
                                                    drMen.DisplayName +
                                            "</a>";
                                htmLM += "<ul>";

                                foreach (var drSub in menus.FindAll(e => e.ParentId == drMen.ParentId).ToList())
                                {
                                    if (drSub.ActionId != drSub.ParentId)
                                    {
                                        htmLM +=
                                        "<li>" +
                                            "<a class='linkk' href='#/" + drSub.ActionId + "' name='" + drSub.ActionId + "' >" +
                                                    drSub.DisplayName + " - " + drSub.Authorize +
                                            "</a>" +
                                        "</li>";
                                    }
                                }
                                htmLM += "</ul>";
                            }
                        }
                    }
                    htmLM += "</li>";
                    htmLM += "</ul>";

                }
                htmLM += "</ul>";

                return htmLM;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion


    }
}