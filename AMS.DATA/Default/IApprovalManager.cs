using AMS.MODEL.Form;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Default
{
    public interface IApprovalManager
    {
        List<Approval> GetApprovalByDept(Int64 deptFId);
        List<Approval> GetApprovalByAppId(Int64 appid);
    }
}
