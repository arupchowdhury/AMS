using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Form
{
    public interface IApplicationManager
    {
        List<ViewForm> Formlist(Int64 deptid);
    }
}
