using AMS.DATA.Default;
using AMS.MODEL.API.HRMS;
using AMS.MODEL.Form;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MANAGER.Default
{
    public class LeaveManager : ICompensatoryLeaveManager
    {

        #region Compensatory
        public List<CompensatoryLeave> GetCompensatories(string empid, int year, int month)
        {
            using (var getWay = new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var appliedlist = getWay.CollectionObject(new CompensatoryLeave()).FindAll(e =>
                    e.CardCode == empid && e.AttendDate.Year == year && e.AttendDate.Month == month);
                    getWay.CloseCon();
                    return appliedlist;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }
        #endregion

    }
}
