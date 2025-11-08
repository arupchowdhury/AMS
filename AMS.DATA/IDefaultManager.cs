using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA
{
    public interface IDefaultManager
    {
        bool Insert<T>(params T[] data);
        bool Update<T>(params T[] data);
        bool Delete<T>(params T[] data);   
        
    }
}
