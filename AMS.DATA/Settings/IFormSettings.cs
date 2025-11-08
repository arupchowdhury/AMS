using AMS.MODEL.Settings;
using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Settings
{
    public interface IFormSettings
    {       
        //List<ViewDeptWiseForm> GetDeotWiseFormList(Int64 deptid);
        List<ViewDeptWiseForm> GetDeotWiseFormList(string sql);
        bool DeptWiseFormTagging(List<DeptWiseForm> deptformlist);
    }
}
