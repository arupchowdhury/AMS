using AMS.MODEL.Securities.AMS.MODEL.Securities;
using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Securities
{
    public interface IUserAuthorization
    {
        List<ViewUsersAction> UsersActions(Int64 formid, Int64 deptid, string usercode);
        bool UpdateAuthoraization(List<UsersAction> list);
    }
}
