using AMS.MODEL.API.HRMS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Formatting;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using AMS.DATA.Settings;
using AMS.MANAGER.Settings;
using AMS.MODEL.Settings;
using AMS.DATA.API;
using AMS.MANAGER.API;
using AMS.DATA.Query;
using AMS.MODEL.ViewModel;

namespace AMS.WEB.Controllers.Settings
{
    public class FromSettingsController : Controller
    {
        // GET: FromSettings
        private readonly IFormSettings formSettings;
        private readonly IHRMS hRMS;
        public FromSettingsController()
        {
            formSettings = new FormSettings();
            hRMS=new HRMS();
        }
        public ActionResult DeptWiseForm()
        {
            return View();
        }
        [HttpPost]
        public JsonResult UpdateSettings(List<DeptWiseForm> fromlist,Int64 DeptId)
        {
            try
            {
                foreach(var fm in fromlist)
                {
                    fm.DeptId=DeptId;
                    if (fm.Id == null||fm.Id==0)
                    {
                        fm.AddedBy = ((ViewEmployee)Session["Employee"]).ID;
                        fm.AddedDate = DateTime.Now;
                    }
                    else
                    {
                        fm.UpdatedBy = ((ViewEmployee)Session["Employee"]).ID;
                        fm.UpdatedDate = DateTime.Now;
                    }                    
                    
                }
                formSettings.DeptWiseFormTagging(fromlist);
                return Json(0);
            }
            catch (Exception ex)
            {
                return Json(ex.ToString());
                throw ex;
            }
        }
        #region Dept
        public JsonResult GetDeptList()
        {
            try
            {               
                List<Department> list = hRMS.DeptList();                
                return Json(list);
            }
            catch (Exception ex)
            {
                return Json(new { ex });
            }                     
            
        }
        public JsonResult GetFormListByDeptId(Int64 deptid)
        {
            try
            {
                var list=formSettings.GetDeotWiseFormList(QuerySettings.Query_deptwiaseform(deptid));
                return Json(list);
            }
            catch (Exception ex)
            {

                return Json(MediaTypeWithQualityHeaderValue .Parse(ex.Message));
            }
        }

        #endregion
    }
}