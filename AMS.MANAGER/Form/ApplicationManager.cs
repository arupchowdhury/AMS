using AMS.DATA.Default;
using AMS.DATA.Form;
using AMS.DATA.Query;
using AMS.MODEL.Form;
using AMS.MODEL.ViewModel;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MANAGER.Form
{
    public class ApplicationManager : IApplicationManager,IApprovalManager
    {
        public List<ViewForm> Formlist(long deptid)
        {
            using(var getWay = new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var list = (deptid == 0) ? getWay.CollectionObjClassMapp(new ViewForm(), QueryForm.FormlistDefault()) :
                        getWay.CollectionObjClassMapp(new ViewForm(), QueryForm.Formlist(deptid));
                    getWay.CloseCon();
                    return list;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }

        public List<Approval> GetApprovalByAppId(long appid)
        {
            throw new NotImplementedException();
        }

        public List<Approval> GetApprovalByDept(long deptFId)
        {
            using(var getWay = new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var res = getWay.CollectionObjClassMapp(new Approval(), QueryDefault.Query_Approval_Stage_By_Dept(deptFId));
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
