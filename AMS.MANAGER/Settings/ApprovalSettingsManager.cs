using AMS.DATA.Settings;
using AMS.MODEL.API.HRMS;
using AMS.MODEL.Settings;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MANAGER.Settings
{
    public class ApprovalSettingsManager : IApprovalStage, IApprovalSettings
    {
        #region Get
        public object cboApprovalStages()
        {
            using (var getWay = new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var cboobj = getWay.PopulateComboBox($"SELECT * FROM Settings.ApprovalStage", "AStageId", "AStageName", "--Select Approval Stage--");
                    getWay.CloseCon();
                    return cboobj;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }

        public string EmployeeList(List<Employee> list)
        {
            using(var getWay = new GetWay())
            {
                try
                {
                    return getWay.HtmlTableHTML(list);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

        public List<ApprovalSettings> GetApprovalStageList(long id)
        {
            using(var getWay = new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var list = getWay.CollectionObject(new ApprovalSettings()).Where(e => e.DFId == id).ToList();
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
        #endregion



        #region Post
        public bool UpdateApprovalStage(List<ApprovalSettings> list)
        {
            using(var getWay=new GetWay())
            {
                try
                {
                    bool status = false;
                    getWay.BeginTran();
                    foreach(var item in list)
                    {
                        if (item.Id == null)
                        {
                            item.Id = getWay.PrimaryKey("ApprovalSettings").Int64Ext();
                            getWay.SaveObject(item);
                        }
                        else
                        {
                            var newobj = getWay.SingleObject(new ApprovalSettings(), $"Id={item.Id}");
                            newobj.DFId = item.DFId;
                            newobj.CardCode = item.CardCode;
                            newobj.AStageId = item.AStageId;
                            newobj.UpdatedBy = item.UpdatedBy;
                            newobj.UpdatedDate = item.UpdatedDate;

                            getWay.UpdateObject(newobj, $"Id={item.Id}");
                        }
                    }
                    getWay.CommitTran();
                    status = true;
                    return status;
                }
                catch (Exception ex)
                {
                    getWay.RollBack();
                    throw ex;
                }
            }
        }
        #endregion

    }
}
