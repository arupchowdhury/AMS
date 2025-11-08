using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MODEL.ViewModel
{
    public class ViewPermission
    {
        public Int64 ModuleId { get; set; }
        public string ModuleName { get; set; }
        public Int64 ParentId { get; set; }
        public Int64 ActionId { get; set; }
        public string DisplayName { get; set; }
        public string Authorize { get; set; }
        public Int32 Seq { get; set; }
        public string Parent { get; set; }
    }
}
