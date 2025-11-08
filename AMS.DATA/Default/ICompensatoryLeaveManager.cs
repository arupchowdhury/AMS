using AMS.MODEL.API.HRMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Default
{
    public interface ICompensatoryLeaveManager
    {
        List<CompensatoryLeave> GetCompensatories(string empid,Int32 year,Int32 month);
    }
}
