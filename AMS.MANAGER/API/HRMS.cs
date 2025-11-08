using AMS.DATA.API;
using AMS.MODEL.API.HRMS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MANAGER.API
{
    public class HRMS : IHRMS
    {
        public List<CompensatoryLeave> CompensatoryLeaveList(string empid, int year, int month)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    client.BaseAddress = new Uri(ConfigurationManager.AppSettings["HRMSURL"]);
                    var responseTask = client.GetAsync($"Leave/Montly_Attendance?empid={empid}&year={year}&month={month}");
                    responseTask.Wait();
                    var result = responseTask.Result;
                    List<CompensatoryLeave> list = null;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<List<CompensatoryLeave>>();
                        readTask.Wait();
                        list = readTask.Result;
                    }
                    return list;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public List<Department> DeptList()
        {
            using (var client = new HttpClient())
            {
                try
                {
                    client.BaseAddress = new Uri(ConfigurationManager.AppSettings["HRMSURL"]);
                    var responseTask = client.GetAsync("Department/GetDeptList");
                    responseTask.Wait();
                    var result = responseTask.Result;
                    List<Department> list = null;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<List<Department>>();
                        readTask.Wait();
                        list = readTask.Result;
                    }
                    return list;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public List<Employee> EmployeeList()
        {
            using (var client = new HttpClient())
            {
                try
                {
                    client.BaseAddress = new Uri(ConfigurationManager.AppSettings["HRMSURL"]);
                    var responseTask = client.GetAsync("Employee/GetEmployees");
                    responseTask.Wait();
                    var result = responseTask.Result;
                    List<Employee> list = null;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<List<Employee>>();
                        readTask.Wait();
                        list = readTask.Result;
                    }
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
