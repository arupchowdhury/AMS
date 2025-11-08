using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Query
{
    public static class QuerySettings
    {
        public static string Query_deptwiaseform(Int64 deptid)
        {
            return $"SELECT Id,T0.FormId,T0.FormName,T1.DeptId,ISNULL(T1.IsTrue,0) IsTrue FROM Settings.FormList T0 \n" +
                $"LEFT JOIN Settings.DeptWiseForm T1 ON T1.FormId = T0.FormId\n" +
                $"WHERE DeptId = {deptid}\n" +
                $"UNION ALL\n" +
                $"SELECT CAST(0 AS BIGINT) Id, T0.FormId, T0.FormName,CAST(0 AS BIGINT) DeptId,CAST(0 AS BIT) IsTrue FROM Settings.FormList T0\n" +               
                $"WHERE T0.FormId NOT IN (SELECT FormId FROM Settings.DeptWiseForm WHERE DeptId={deptid})";
        }
        public static string Query_deptwiaseformView(Int64 deptid)
        {
            var deptwiaseformView = $"SELECT Id,DeptId,T1.FormName,T1.FormId FROM [Settings].[DeptWiseForm] T0\n" +
                $"LEFT JOIN Settings.FormList T1 ON T1.FormId = T0.FormId WHERE DeptId = {deptid}";
            return deptwiaseformView;
        }
    }
}
