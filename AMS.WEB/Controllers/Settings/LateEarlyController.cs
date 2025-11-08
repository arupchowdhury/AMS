using AMS.DATA.Settings;
using AMS.MANAGER.Settings;
using AMS.MODEL.Settings;
using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AMS.WEB.Controllers.Settings
{
    public class LateEarlyController : Controller
    {
        private readonly ICompensatorySlab slab;
        public LateEarlyController()
        {
            slab = new DefaultSettings();
        }
        public ActionResult LateEarlySlab()
        {
            return View();
        }
        [HttpPost]
        public JsonResult UpdateSlab(List<LateEarlySlab> slabs)
        {
            try
            {
                foreach(var item in slabs)
                {                    
                    if (item.Id == null)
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
                if (!ModelState.IsValid)
                {
                    throw new Exception("");
                }
                var res = slab.UpdateSlab(slabs);
                if(res == false)
                {
                    throw new Exception("Updae Error");
                }
                return Json(0);
            }
            catch (Exception ex)
            {
                return Json(ex.Message + " : " + ex.StackTrace);                
            }
        }
        #region Get
        public JsonResult GetSlabs()
        {
            try
            {
                var res=slab.GetSlabs();
                return Json(res);
            }
            catch (Exception ex)
            {
                return Json(ex.Message+" : "+ex.StackTrace);
                throw ex;
            }
        }
        #endregion
    }
}