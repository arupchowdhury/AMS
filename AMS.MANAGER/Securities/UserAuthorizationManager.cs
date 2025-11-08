using AMS.DATA.Query;
using AMS.DATA.Securities;
using AMS.MODEL.Securities;
using AMS.MODEL.Securities.AMS.MODEL.Securities;
using AMS.MODEL.ViewModel;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MANAGER.Securities
{
    public class UserAuthorizationManager : IUserAuthorization,IGeneralAuth
    {
        #region IUserAuthorization
        public bool UpdateAuthoraization(List<UsersAction> list)
        {
            using (var getWay = new GetWay())
            {
                bool response = false;
                try
                {
                    getWay.BeginTran();
                    foreach (var user in list)
                    {
                        if (user.Id == null || user.Id == 0)
                        {
                            user.Id = getWay.PrimaryKey("UserAuth").Int64Ext();
                            getWay.SaveObject(user);
                        }
                        else
                        {
                            var newuseract = getWay.SingleObject(new UsersAction(), $"Id={user.Id}");
                            if (newuseract == null)
                            {
                                throw new Exception("Custom exception :Data not found excepton");
                            }

                            getWay.UpdateObject(user, $"Id={user.Id}");
                        }
                    }
                    response = true;
                    getWay.CommitTran();
                    return response;
                }
                catch (Exception ex)
                {
                    response = false;
                    getWay.RollBack();
                    throw ex;
                }
            }
        }
        public List<ViewUsersAction> UsersActions(Int64 formid, Int64 deptid, string usercode)
        {
            using (var getWay = new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var useractions = getWay.CollectionObjClassMapp(new ViewUsersAction(), QuerySecurities.Query_users_action_list(formid, deptid, usercode));
                    getWay.CloseCon();
                    return useractions;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }
        #endregion
        #region IGeneralAuth
        public bool UpdateGenPermission(ActionPermission action)
        {
            using(var getWay = new GetWay())
            {
                try
                {
                    bool status = false;
                    getWay.BeginTran();
                    if (action.SI == null)
                    {
                        action.SI = getWay.PrimaryKey("Permission").Int64Ext();
                        getWay.SaveObject(action);
                    }
                    else
                    {
                        var actionobj = getWay.SingleObject(new ActionPermission(), $"SI={action.SI}");
                        if(actionobj == null)
                        {
                            throw new Exception("Data not found");
                        }
                        actionobj.IsAuthorize = action.IsAuthorize;
                        actionobj.ModifiedBy= action.ModifiedBy;
                        actionobj.ModifiedDate= action.ModifiedDate;

                        getWay.UpdateObject(actionobj, $"SI={actionobj.SI}");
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
        public List<ViewPermission> GenUserAuthList(long usercode)
        {
            using(var getWay = new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var list = getWay.CollectionObjClassMapp(new ViewPermission(), QuerySecurities.Query_permission_list(usercode));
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

    }
}
