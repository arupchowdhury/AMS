using AMS.MODEL.API.HRMS;
using BGW.APIMANAGER.HRMS.Interface;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BGW.APIMANAGER.HRMS
{
    public class HRMSManager : IDepartment, IEmployee, ILeave
    {
        //public List<CompensatoryLeave> Compensatories(string empid, int year, short month)
        //{
        //    using(var getWay=new GetWay())
        //    {
        //        try
        //        {
        //            getWay.OpenCon();
        //            var list = getWay.CollectionObjCustomMapp(new CompensatoryLeave(), "MapParameter_API", Query_HRMS.Query_Monthly_Attendance(empid, year, month));
        //            getWay.CloseCon();
        //            return list;
        //        }
        //        catch (Exception ex)
        //        {
        //            getWay.CloseCon();
        //            throw ex;
        //        }
        //    }
        //}

        public List<CompensatoryLeave> Compensatories(string empid, int year, int month)
        {
            using (var getWay = new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var list = getWay.CollectionObjCustomMapp(new CompensatoryLeave(), "MapParameter_API", Query_HRMS.Query_Monthly_Attendance(empid, year, month));
                    getWay.CloseCon();
                    return list;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }

        public List<Department> DeptList()
        {
            using(var getWay=new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var list = getWay.CollectionObjCustomMapp(new Department(), "MapParameter", 
                        $"SELECT CAST(DEPARTMENT_SERIAL AS INT)DEPARTMENT_SERIAL,DEPARTMENT_NAME FROM HRS_DEPARTMENT ORDER BY DEPARTMENT_SERIAL");
                    getWay.CloseCon();
                    return list;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public List<Employee> GetEmployees()
        {
            using (var getWay = new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var list = getWay.CollectionObjCustomMapp(new Employee(), "MapParameter",
                        $"SELECT EMP_CARD_NO,EMP_NAME,DIVISION_NAME,DEPARTMENT_NAME,DESIGNATION_NAME,EMP_JOIN_DATE,\n" +
                        $"GRADE_NAME,EMP_TERMINATION_DATE FROM HRS_EMPLOYEE \n" +
                        $"WHERE EMP_TERMINATION_DATE>GETDATE() AND DESIGNATION_NAME NOT IN('Casual Worker')");
                    getWay.CloseCon();
                    return list;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
