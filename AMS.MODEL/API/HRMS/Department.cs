using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MODEL.API.HRMS
{
    public class Department:BaseClass
    {
        public Int32 DeptId { get; set; }
        public string DeptName { get; set; }

        public override object MapParameter(IDataReader reader)
        {
            return new Department
            {
                DeptId = reader.GetInt32("DEPARTMENT_SERIAL"),
                DeptName = reader.GetToString("DEPARTMENT_NAME")
            };
        }
    }
}
