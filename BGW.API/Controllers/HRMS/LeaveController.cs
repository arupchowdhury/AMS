using BGW.APIMANAGER.HRMS;
using BGW.APIMANAGER.HRMS.Interface;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
//using System.Web.Mvc;

namespace BGW.API.Controllers.HRMS
{
    public class LeaveController : ApiController
    {
        private readonly ILeave leave;
        public LeaveController()
        {
            ConnectionStrName.GetConStrName("HRMS");
            leave = new HRMSManager();
        }
        [HttpGet]
        public IHttpActionResult Test()
        {
            return Ok("Hello");
        }
        [HttpGet]
        public IHttpActionResult Montly_Attendance(string empid,Int32 year,Int32 month)
        {
            try
            {
                var list = leave.Compensatories(empid, year, month);
                return Ok(list);
            }
            catch (Exception ex)
            {

                return Ok(ex.Message);
            }
        }
    }
}