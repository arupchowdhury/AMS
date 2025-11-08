using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Query
{
    public static class QuerySecurities
    {
        public static string Query_users_action_list(Int64 formid,Int64 deptid, string usercode)
        {
            string query = $"SELECT T1.Id,T1.UserCode,T0.FormId,T0.ActionId,T0.DisplayName ActionName,CAST(ISNULL(T1.Authorize,0) AS BIT)Authorize,\n" +
                $"T2.Id DepfWiseFormId,T2.DeptId FROM Securities.FormAction T0\n" +
                $"LEFT JOIN Securities.UsersAction T1 ON T1.ActionId = T0.ActionId\n" +
                $"JOIN Settings.DeptWiseForm T2 ON T2.FormId = T0.FormId\n" +
                $"WHERE T0.FormId={formid} AND T2.DeptId = {deptid} AND T1.UserCode = '{usercode}'\n" +
                $"UNION ALL\n" +
                $"SELECT T1.Id,T1.UserCode,T0.FormId,T0.ActionId,T0.DisplayName ActionName,CAST(ISNULL(T1.Authorize, 0) AS BIT)Authorize,\n" +
                $"T2.Id DepfWiseFormId, T2.DeptId FROM Securities.FormAction T0\n" +
                $"LEFT JOIN Securities.UsersAction T1 ON T1.ActionId = T0.ActionId\n" +
                $"JOIN Settings.DeptWiseForm T2 ON T2.FormId = T0.FormId\n" +
                $"WHERE T0.FormId={formid} AND T2.DeptId = {deptid} AND T1.UserCode IS NULL";

            return query;
        }
        public static string Query_permission_list(Int64 usercode)
        {
            string query = $" SELECT T0.ModuleId,T0.ModuleName,T1.ParentId,T1.ActionId,T1.DisplayName,'Not authorize' Authorize,T1.Seq,\n" +
                $"CASE WHEN T1.ParentId = T1.ActionId AND T1.ControllerName IS NULL THEN 'Parent' ELSE '' END Parent FROM Securities.Module T0, \n" +
                $"Securities.ActionList T1 WHERE T0.ModuleId = T1.ModuleId AND T1.IsActive <> 0 \n" +
                $"AND T1.ActionId NOT IN(SELECT RefActionCode FROM[Securities].[ActionPermission] WHERE RefUserCode = {usercode})\n" +
                $"UNION ALL\n " +
                $"SELECT T0.ModuleId,T0.ModuleName,T1.ParentId,T1.ActionId,T1.DisplayName,'Authorize' Authorize,T1.Seq,\n " +
                $"CASE WHEN T1.ParentId = T1.ActionId AND T1.ControllerName IS NULL THEN 'Parent' ELSE '' END Parent FROM Securities.Module T0, \n" +
                $"Securities.ActionList T1\n" +
                $"WHERE T0.ModuleId = T1.ModuleId AND T1.IsActive <> 0\n" +
                $"AND T1.ActionId IN(SELECT RefActionCode FROM[Securities].[ActionPermission] WHERE RefUserCode = {usercode})";
            return query;
        }
    }
}
