using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.APIMANAGER.HRMS
{
    public static class Query_HRMS
    {
        public static string Query_Monthly_Attendance(string empid, Int32 year, Int32 month)
        {
            var query = $"SELECT T1.EMP_CARD_NO, T1.EMP_NAME,T1.DESIGNATION_NAME,T1.DIVISION_NAME,T2.ATTEN_DATEIN ,DATENAME(dw,T2.ATTEN_DATEIN) [DayName] ,DATENAME(YY,T2.ATTEN_DATEIN) [Year],\n" +
                $"T2.SHIFT_NAME ,T2.ATTEN_TIMEIN,T2.ATTEN_TIMEOUT,T2.ATTEN_STATUS,T2.ATTEN_OT_TOTAL,T2.ATTEN_OT_WEEKEND,\n" +
                $"T2.ATTEN_OT_EXTRA ,T2.ATTEN_LATE ,T2.ATTEN_EARLY_OUT ,T2.ATTEN_CPL_LEAVE_USED ,T2.Atten_Comments,DAY(T2.ATTEN_DATEIN)Seq\n" +
                $"FROM HRs_EMPLOYEE T1, PAY_TRANS_WORK_ATTENDANCE T2 WHERE T1.EMP_CARD_NO = T2.EMP_CARD_NO\n" +
                $" AND T1.EMP_CARD_NO = '{empid}'  AND MONTH(T2.ATTEN_DATEIN)= {month}  AND YEAR(T2.ATTEN_DATEIN) = {year} AND T2.ATTEN_DATEIN <= GETDATE()\n" +
                $" ORDER BY T2.ATTEN_DATEIN";
            return query;
        }
    }
}
