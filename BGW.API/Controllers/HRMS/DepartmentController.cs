using BGW.APIMANAGER.HRMS;
using BGW.APIMANAGER.HRMS.Interface;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace BGW.API.Controllers.HRMS
{   
    public class DepartmentController : ApiController
    {
        private readonly IDepartment department;
        public DepartmentController()
        {
            ConnectionStrName.GetConStrName("HRMS");
            department = new HRMSManager();
        }
        public IHttpActionResult GetDeptList()
        {
            try
            {
                var list=department.DeptList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);                
            }
        }

    }
}
