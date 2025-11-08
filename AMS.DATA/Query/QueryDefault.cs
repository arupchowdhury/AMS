using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Query
{
    public static class QueryDefault
    {
        public static string Query_Approval_Stage_By_Dept(Int64 deptFId)
        {
            return $"SELECT CAST(0 AS BIGINT)Id,CAST(0 AS BIGINT)AppIdRef,Id SettingsId,DFId [DFId],\n" +
                $"AStageId [AStageId],CardCode [CardCode],Sequence[Sequence],CAST(0 AS INT) AppStatus \n" +
                $"FROM Settings.ApprovalSettings WHERE DFId = {deptFId}";
        }
    }
}
