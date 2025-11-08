using AMS.MODEL.Securities;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MODEL.API.HRMS
{
    public class Employee
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Divission { get; set; }
        public string Dept { get; set; }
        public string Designation { get; set; }
        [Browsable(true)]
        //[DisplayName("InActive Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = StaticInfo._DateformatebdPropDB)]
        public DateTime JoiningDate { get; set; }
        public string Grade { get; set; }
        //EMP_CARD_NO,EMP_NAME,DIVISION_NAME,DEPARTMENT_NAME,DESIGNATION_NAME,EMP_JOIN_DATE,GRADE_NAME

        public object MapParameter(IDataReader reader)
        {
            return new Employee
            {
                EmployeeId = reader.GetToString("EMP_CARD_NO"),
                EmployeeName = reader.GetToString("EMP_NAME"),
                Divission = reader.GetToString("DIVISION_NAME"),
                Dept = reader.GetToString("DEPARTMENT_NAME"),
                Designation = reader.GetToString("DESIGNATION_NAME"),
                JoiningDate = reader.GetDateTime("EMP_JOIN_DATE"),
                Grade = reader.GetToString("GRADE_NAME")
            };
        }
    }
}
