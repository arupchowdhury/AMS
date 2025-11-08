using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MODEL.ViewModel
{
    public class ViewUsersAction
    {
        public Int64 Id { get; set; }
        public string UserCode { get; set; }
        public Int64 FormId { get; set; }
        public Int64 ActionId { get; set; }
        public string ActionName { get; set; }
        public Int64 DeptId { get; set; }
        public bool Authorize { get; set; }
        public Int64 DepfWiseFormId { get; set; }
    }
}
