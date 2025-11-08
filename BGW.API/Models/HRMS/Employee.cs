using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace BGW.API.Models.HRMS
{
    public class Employee:BaseClass
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public DateTime Joining { get; set; }

        public override object MapParameter(IDataReader reader)
        {
            return new Employee
            {
               EmployeeCode = reader.GetToString("EMP_CARD_NO"),
               EmployeeName=reader.GetToString("EMP_NAME"),
               Department= reader.GetToString("DEPARTMENT_NAME"),
               Designation= reader.GetToString("DESIGNATION_NAME"),
               Joining= reader.GetDateTime("EMP_JOIN_DATE"),
            };
        }
    }
}