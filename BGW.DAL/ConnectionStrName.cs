using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.DAL
{
    public static class ConnectionStrName
    {
        public static string ConStrName { get; set; } = string.Empty;
        public static void GetConStrName(string name)
        {
            try
            {
                if(name == null || name == string.Empty)
                {
                    ConStrName = "Arup";
                }
                else
                {
                    ConStrName = name;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
