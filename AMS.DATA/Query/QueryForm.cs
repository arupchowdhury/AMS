using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Query
{
    public static class QueryForm
    {
        public static string Formlist(Int64 deptid)
        {
            var query = $"SELECT T1.FormName,T2.ActionName,T2.Controller FROM Settings.DeptWiseForm T0, \n" +
                $"Settings.FormList T1, Securities.FormAction T2\n" +
                $"WHERE T0.FormId = T1.FormId AND T0.FormId = T2.FormId AND T2.DisplayName = 'View' AND DeptId = {deptid}";
            return query;
        }
        public static string FormlistDefault()
        {
            var query = $"SELECT T1.FormName,T2.ActionName,T2.Controller FROM Settings.FormList T1, Securities.FormAction T2\n" +
                $"WHERE T1.FormId = T2.FormId AND T2.DisplayName = 'View'";
            return query;
        }
    }
}
