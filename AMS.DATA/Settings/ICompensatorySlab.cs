using AMS.MODEL.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DATA.Settings
{
    public interface ICompensatorySlab
    {
        List<LateEarlySlab> GetSlabs();
        bool UpdateSlab(List<LateEarlySlab> slabs);
    }
}
