using AMS.MODEL.API.HRMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.APIMANAGER.HRMS.Interface
{
    public interface IDepartment
    {
        List<Department> DeptList();
    }
}
