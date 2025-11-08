using AMS.MODEL.API.HRMS;
using AMS.MODEL.Securities;
using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Securities
{
    public interface IUser
    {
        bool InsertUser(Registration registration);
        bool UpdateUser(Registration registration);
        bool ChangePassword(string email);
        List<Employee> ActiveEmployees(Int64 deptid);
        List<Registration> UserList();
        ViewEmployee CheckUser(string code,string pass);
    }
}
