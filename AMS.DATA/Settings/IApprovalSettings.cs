using AMS.MODEL.API.HRMS;
using AMS.MODEL.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Settings
{
    public interface IApprovalSettings
    {
        bool UpdateApprovalStage(List<ApprovalSettings> list);
        List<ApprovalSettings> GetApprovalStageList(Int64 id);
        string EmployeeList(List<Employee> list);

    }
}
