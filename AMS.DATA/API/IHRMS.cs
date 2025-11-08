using AMS.MODEL.API.HRMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.API
{
    public interface IHRMS
    {
        List<Department> DeptList();
        List<Employee> EmployeeList();
        List<CompensatoryLeave> CompensatoryLeaveList(string empid, Int32 year, Int32 month);
    }
}
