using AMS.MODEL.API.HRMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.APIMANAGER.HRMS.Interface
{
    public interface ILeave
    {
        List<CompensatoryLeave> Compensatories(string empid, Int32 year, Int32 month);
    }
}
