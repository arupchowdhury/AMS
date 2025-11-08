using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA
{
    public interface IGenericData
    {
        List<T> GetList<T>() where T : new();
        List<T> GetList<T>(params T[] parm) where T : new();
        T GetObject<T>(params T[] parm) where T : new();
        T GetObject<T>() where T:new();
    }
}
