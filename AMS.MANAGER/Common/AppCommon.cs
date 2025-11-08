using AMS.DATA.Default;
using AMS.DATA.Query;
using AMS.MODEL.Form;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MANAGER.Common
{
    public class AppCommon : IApprovalManager
    {
        public List<Approval> GetApprovalByAppId(long appid)
        {
            using(var getWay=new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var res=getWay.CollectionObject(new Approval()).FindAll(e=>e.AppIdRef == appid);
                    getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }

        public List<Approval> GetApprovalByDept(long deptFId)
        {
            using(var getWay=new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var res=getWay.CollectionObjClassMapp(new Approval(),QueryDefault.Query_Approval_Stage_By_Dept(deptFId));
                    getWay.CloseCon();
                    return res;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }
    }
}
