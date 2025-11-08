using AMS.DATA.API;
using AMS.DATA.Query;
using AMS.DATA.Settings;
using AMS.MANAGER.API;
using AMS.MANAGER.Settings;
using AMS.MODEL.Settings;
using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace AMS.WEB.Controllers.Settings
{
    public class ApprovalSettingsController : Controller
    {
        private readonly IHRMS hRMS;
        private readonly IFormSettings formSettings;
        private readonly IApprovalStage stage;
        private readonly IApprovalSettings approval;
        public ApprovalSettingsController()
        {
            hRMS=new HRMS();
            formSettings = new FormSettings();
            stage=new ApprovalSettingsManager();
            approval=new ApprovalSettingsManager();
        }
        public ActionResult FormApproval()
        {
            var deptlist = hRMS.DeptList();
            var selectListItem = new List<SelectListItem> { new SelectListItem { Value = "", Text = "--Select Dept.--",Selected=true } };
            foreach (var dept in deptlist)
            {
                selectListItem.Add(new SelectListItem()
                {
                    Value = dept.DeptId.ToString(),
                    Text = dept.DeptName.ToString(),
                    Selected = false
                });
            }
            ViewBag.CBODept=selectListItem;
            return View();
        }
        [HttpPost]
        public JsonResult UpdateApproval(List<ApprovalSettings> settings,Int64 Id)
        {
            try
            {
                foreach(var item in settings)
                {
                    item.DFId = Id;
                    if(item.Id == null)
                    {
                        item.AddedBy = ((ViewEmployee)Session["Employee"]).ID;
                        item.AddedDate = DateTime.Now;
                    }
                    else
                    {
                        item.UpdatedBy = ((ViewEmployee)Session["Employee"]).ID;
                        item.UpdatedDate = DateTime.Now;
                    }                    
                }
                var res = approval.UpdateApprovalStage(settings);
                if (res == false)
                    throw new NotImplementedException();
                return Json(0);
            }
            catch (Exception ex)
            {
                return Json(ex.ToString());                
            }
        }

        #region Get
        public JsonResult GetDeptWiseForm(Int64 deptid)
        {
            try
            {
                var deptlist = hRMS.DeptList();
                var viewformlist = formSettings.GetDeotWiseFormList(QuerySettings.Query_deptwiaseformView(deptid));              

                var list = (from dept in deptlist
                            join form in viewformlist on dept.DeptId equals form.DeptId
                            select new { form.Id, form.DeptId, dept.DeptName, form.FormId, form.FormName }).ToList();
                return Json(list);
            }
            catch (Exception ex)
            {
                return Json("error");
            }
        }
        public JsonResult CBOApprovalStages()
        {
            try
            {
                var cbostage= stage.cboApprovalStages();               
                return Json(cbostage);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public JsonResult GetApprovalStageList(Int64 id)
        {
            try
            {                
                var list = approval.GetApprovalStageList(id);
                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(ex);
                throw;
            }
        }
        public JsonResult EmployeeList()
        {
            try
            {
                var list = hRMS.EmployeeList();
                var modal=approval.EmployeeList(list);
                return Json(modal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion
    }
}