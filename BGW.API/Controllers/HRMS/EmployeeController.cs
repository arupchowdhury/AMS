using AMS.MODEL.API.HRMS;
using BGW.APIMANAGER.HRMS;
using BGW.APIMANAGER.HRMS.Interface;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace BGW.API.Controllers.HRMS
{
    public class EmployeeController : ApiController
    {
        private readonly IEmployee employee;
        public EmployeeController()
        {
            ConnectionStrName.GetConStrName("HRMS");
            employee = new HRMSManager();
        }
        public IHttpActionResult GetEmployees()
        {
            try
            {
                List<Employee> employees=employee.GetEmployees();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }
    }
}
