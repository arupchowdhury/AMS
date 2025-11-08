using AMS.DATA;
using AMS.DATA.Query;
using AMS.DATA.Settings;
using AMS.MODEL.API.HRMS;
using AMS.MODEL.Securities;
using AMS.MODEL.Settings;
using AMS.MODEL.ViewModel;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MANAGER.Settings
{
    public class FormSettings :IFormSettings
    {       
        public List<ViewDeptWiseForm> GetDeotWiseFormList(string sql)
        {
            using(var getWay=new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var formlist = getWay.CollectionObjClassMapp(new ViewDeptWiseForm(), sql);
                    getWay.CloseCon();
                    return formlist;
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }
        public bool DeptWiseFormTagging(List<DeptWiseForm> deptformlist)
        {
            using(var getWay=new GetWay())
            {
                try
                {
                    getWay.BeginTran();
                    foreach(var deptform in deptformlist)
                    {
                        if (deptform.Id == null || deptform.Id==0)
                        {
                            deptform.Id = getWay.PrimaryKey("DeptForm").Int64Ext();
                            getWay.SaveObject(deptform);
                        }
                        else
                        {
                            var obj = getWay.SingleObject(new DeptWiseForm(), $"Id={deptform.Id}");
                            obj.IsTrue = deptform.IsTrue;
                            obj.UpdatedBy = deptform.UpdatedBy;
                            obj.UpdatedDate = deptform.UpdatedDate; 
                            getWay.UpdateObject(obj, $"Id={deptform.Id}");
                        }
                    }
                    getWay.CommitTran();
                    return true;
                }
                catch (Exception ex)
                {
                    getWay.RollBack();
                    throw ex;
                }
            }
        }        
    }
}
