using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MODEL.ViewModel
{
    public class ViewDeptWiseForm
    {
        public Int64 Id { get; set; }
        public Int64 FormId { get; set; }
        public string FormName { get; set; }
        public Int64 DeptId { get; set; }
        public string DeptName { get; set; }    
        public bool IsTrue { get; set; }
    }
}
