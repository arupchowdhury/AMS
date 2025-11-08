using AMS.MODEL.Securities;
using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Securities
{
    public interface IGeneralAuth
    {
        List<ViewPermission> GenUserAuthList(Int64 usercode);
        bool UpdateGenPermission(ActionPermission  action);
    }
}
