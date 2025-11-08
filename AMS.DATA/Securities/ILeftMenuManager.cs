using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Securities
{
    public interface ILeftMenuManager
    {
        //List<T> GetList<T>() where T : new();
        //List<T> GetList<T>(params T[] parm) where T : new();
        ViewLeftMenu GetObject(params object[] parm);
        ViewLeftMenu GetObject();
    }
}
