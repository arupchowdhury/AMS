using AMS.DATA;
using AMS.DATA.Securities;
using AMS.MODEL.Securities;
using AMS.MODEL.ViewModel;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MANAGER.Securities
{
    public class LeftMenuManager : IDefaultManager, ILeftMenuManager
    {
        public bool Delete<T>(params T[] data)
        {
            throw new NotImplementedException();
        }        
        public ViewLeftMenu GetObject()
        {
            using (var getWay = new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var modules = getWay.CollectionObject(new Module());
                    var actionlist = getWay.CollectionObject(new ActionList());
                    var leftmenus = new ViewLeftMenu();
                    leftmenus.Modules = modules;
                    leftmenus.Actions = actionlist;
                    getWay.CloseCon();
                    return leftmenus;                    
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }

        public ViewLeftMenu GetObject(params object[] parm)
        {
            using (var getWay = new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var modules = getWay.CollectionObject(new Module());
                    var actionlist = getWay.CollectionObject(new ActionList());
                    var leftmenus = new ViewLeftMenu();
                    leftmenus.Modules = modules;
                    leftmenus.Actions = actionlist;
                    getWay.CloseCon();
                    return leftmenus;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }

        public bool Insert<T>(params T[] data)
        {
            throw new NotImplementedException();
        }

        public bool Update<T>(params T[] data)
        {
            throw new NotImplementedException();
        }        
    }
}
