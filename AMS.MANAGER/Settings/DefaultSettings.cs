using AMS.DATA.Settings;
using AMS.MODEL.Settings;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MANAGER.Settings
{
    public class DefaultSettings : ICompensatorySlab
    {
        public List<LateEarlySlab> GetSlabs()
        {
            using(var getWay=new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var result = getWay.CollectionObject(new LateEarlySlab());
                    getWay.CloseCon();
                    return result;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }

        public bool UpdateSlab(List<LateEarlySlab> slabs)
        {
            using (var getWay = new GetWay()) 
            {
                try
                {
                    bool status = false;
                    getWay.BeginTran();
                    foreach(var item in slabs)
                    {
                        if (item.Id == null)
                        {
                            item.Id = getWay.PrimaryKey("CompSlab").Int64Ext();
                            getWay.SaveObject(item);
                        }
                        else
                        {
                            var newobj = getWay.SingleObject(new LateEarlySlab(), $"Id={item.Id}");
                            item.AddedBy = newobj.AddedBy;
                            item.AddedDate = newobj.AddedDate;
                            getWay.UpdateObject(item, $"Id={item.Id}");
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
    }
}
