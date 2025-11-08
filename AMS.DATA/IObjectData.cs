using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA
{
    internal interface IObjectData
    {
        object GetObject<T>(params T[] parm);
        object GetList<T>();
        object GetList<T>(params T[] parm);
    }
}
