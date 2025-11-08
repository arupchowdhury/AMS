using AMS.DATA.API;
using AMS.DATA.Securities;
using AMS.MANAGER.API;
using AMS.MODEL.API.HRMS;
using AMS.MODEL.Securities;
using AMS.MODEL.ViewModel;
using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MANAGER.Securities
{
    public class User : IUser
    {
        private readonly IHRMS hRMS;
        public User()
        {
            hRMS = new HRMS();
        }
        public List<Employee> ActiveEmployees(Int64 deptid)
        {
            using(var getWay= new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var users = getWay.CollectionObject(new Registration());
                    getWay.CloseCon();
                    if(users != null)
                    {
                        return new List<Employee>();
                    }
                    var newusers= new List<Registration>();
                    if (deptid == 0)
                    {
                        newusers = users;
                    }
                    else
                    {
                        newusers=users.FindAll(e=>e.Dept==deptid);
                    }
                    
                    var employees = hRMS.EmployeeList();
                    List<Employee> newemployee = null;
                    foreach (var user in newusers)
                    {
                        newemployee.Add(employees.FirstOrDefault(e=>e.EmployeeId==user.CardCode));
                    }
                    return newemployee;
                }
                catch (Exception ex)
                {
                    getWay.CloseCon();
                    throw ex;
                }
            }
        }

        public bool ChangePassword(string email)
        {
            throw new NotImplementedException();
        }

        public ViewEmployee CheckUser(string code, string pass)
        {
            using(var getWay=new GetWay())
            {
                try
                {
                    ViewEmployee viewemp = null;
                    getWay.OpenCon();
                    var user=getWay.CollectionObject(new Registration()).First(e=>e.CardCode==code && e.Password==pass);
                    if (user == null) 
                    { 
                        throw new Exception("User code or password is not correct."); 
                    }
                    if (user.CardCode == "000.000")
                    {
                        viewemp = new ViewEmployee { ID = (Int64)user.Id, EmployeeId = user.CardCode };                        
                    }
                    else
                    {
                        var employee = hRMS.EmployeeList().Find(e => e.EmployeeId == user.CardCode);
                        viewemp = employee.Cats(new ViewEmployee());
                        viewemp.ID = (Int64)user.Id;
                    }
                    
                    if(viewemp == null)
                    {
                        throw new Exception("User code correct.");
                    }
                    return viewemp;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public bool InsertUser(Registration registration)
        {
            using(var getWay=new GetWay())
            {
                try
                {
                    bool status = false;
                    getWay.BeginTran();
                    var user = getWay.SingleObject(new Registration(), $"CardCode='{registration.CardCode}'");
                    if(user != null)
                    {
                        throw new Exception($"User '{registration.CardCode}' already exist");
                    }
                    registration.Id = getWay.PrimaryKey("User").Int64Ext();
                    getWay.SaveObject(registration);
                    getWay.CommitTran();
                    status = true;
                    return status;

                }
                catch (Exception ex)
                {
                    getWay.RollBack();
                    throw ex;
                }
            }
            
        }

        public bool UpdateUser(Registration registration)
        {
            using (var getWay = new GetWay())
            {
                try
                {
                    bool status = false;
                    getWay.BeginTran();
                    var user = getWay.SingleObject(new Registration(), $"CardCode='{registration.CardCode}'");
                    if (user == null)
                    {
                        throw new Exception($"User '{registration.CardCode}' doesn't exist");
                    }
                    user.UpdatedBy = registration.UpdatedBy;
                    user.UpdatedDate= registration.UpdatedDate;
                    user.UserType = registration.UserType;
                    getWay.UpdateObject(user,$"Id={user.Id}");
                    getWay.CommitTran();
                    status = true;
                    return status;

                }
                catch (Exception ex)
                {
                    getWay.RollBack();
                    throw ex;
                }
            }
        }

        public List<Registration> UserList()
        {
            using(var getWay= new GetWay())
            {
                try
                {
                    getWay.OpenCon();
                    var list = getWay.CollectionObject(new Registration());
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
    }
}
