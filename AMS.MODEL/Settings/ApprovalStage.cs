using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MODEL.Settings
{
    public class ApprovalStage
    {
        public Int64 AStageId { get; set; }
        public string AStageName { get; set; }
        public bool IsSystemData { get; set; }
    }
}
