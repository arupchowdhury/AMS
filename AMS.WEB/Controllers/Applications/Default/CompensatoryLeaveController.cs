using AMS.DATA.API;
using AMS.DATA.Default;
using AMS.DATA.Settings;
using AMS.MANAGER.API;
using AMS.MANAGER.Common;
using AMS.MANAGER.Default;
using AMS.MANAGER.Settings;
using AMS.MODEL.API.HRMS;
using AMS.MODEL.Form;
using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AMS.WEB.Controllers.Applications.Default
{
    public class CompensatoryLeaveController : Controller
    {
        private readonly IHRMS hRMS;
        private readonly ICompensatoryLeaveManager compensatory;
        private readonly ICompensatorySlab slab;
        private readonly IApprovalManager approval;
        public CompensatoryLeaveController()
        {
            hRMS = new HRMS();
            compensatory = new LeaveManager();
            slab = new DefaultSettings();
            approval = new AppCommon();

        }
        public ActionResult View_ComLeave()
        {
            var model = (ViewEmployee)Session["Employee"];            
            return View((model.ID==1)?null:model);
        }
        public JsonResult Insert_ComLeave(List<CompensatoryLeave> compensatories)
        {
            try
            {
                return Json(0);
            }
            catch (Exception)
            {

                throw;
            }
        }
        #region Get
        public JsonResult GetCompesatoryList(string empid, Int32 year, Int32 month)
        {
            try
            {
                var slablist = slab.GetSlabs();
                List<CompensatoryLeave> compapplist= compensatory.GetCompensatories(empid, year, month);
                List<CompensatoryLeave> compnewlist =hRMS.CompensatoryLeaveList(empid, year, month);
                List<CompensatoryLeave> newlist = null;                
                newlist = (from a in compnewlist
                               join b in compapplist 
                               on new
                              {
                                  a.CardCode,
                                  a.AttendDate
                              } equals new
                              {
                                  b.CardCode,
                                  b.AttendDate
                              }
                              into abc
                              from ab in abc.DefaultIfEmpty()
                              select new
                              {
                                  SI=ab.SI==0?a.SI:ab.SI,
                                  CardCode = a.CardCode,
                                  CardName = a.CardName,
                                  Designation = a.Designation,
                                  Division = a.Division,
                                  AttendDate = a.AttendDate,
                                  DayNme = a.DayNme,
                                  YearName = a.YearName,
                                  ShiftName = a.ShiftName,
                                  TimeInAct = a.TimeInAct,
                                  TimeOtAct = a.TimeOtAct,
                                  AttendStatus = a.AttendStatus,
                                  OT = a.OT,
                                  OTWeekEnd = a.OTWeekEnd,
                                  AttendOTExtra = a.AttendOTExtra,
                                  LateAct = a.LateAct,
                                  EarlyOutAct = a.EarlyOutAct,
                                  AttendLeaveUsed = a.AttendLeaveUsed,
                                  AttendComment = a.AttendComment,
                                  DefaultIn = a.DefaultIn,
                                  DefaultOut = a.DefaultOut,
                                  InRound = ab.InRound,
                                  OutRound = ab.OutRound,
                                  LateRound = ab.LateRound,
                                  EarlyRound = ab.EarlyRound,
                                  ApplicatonStatus = ab.ApplicatonStatus,
                                  Publish = ab.Publish,
                                  Squ= ab.Squ==null?a.Squ.ToString():ab.Squ.ToString(),
                              })as List<CompensatoryLeave>;
                if (compapplist.Count == 0)
                {
                    newlist = compnewlist;
                }
                newlist.FindAll(e => e.Division == "Head Office").ForEach(e => { e.DefaultIn = "09:00:00";e.DefaultOut = "17:30:00";});
                newlist.FindAll(e => e.Division == "Factory Office").ForEach(e => { e.DefaultIn = "08:00:00";e.DefaultOut = "16:30:00"; });

                foreach (var comp in newlist.Where(e=>e.LateAct>0 || e.EarlyOutAct>0))
                {
                    if (comp.LateAct > 0)
                    {
                        comp.LateRound = slablist.Find(e=>Convert.ToDateTime(e.LateF)<= Convert.ToDateTime(comp.TimeInAct) && Convert.ToDateTime(e.LateT)>= Convert.ToDateTime(comp.TimeInAct)).LateDuration;
                        comp.InRound = slablist.Find(e => Convert.ToDateTime(e.LateF) <= Convert.ToDateTime(comp.TimeInAct) && Convert.ToDateTime(e.LateT) >= Convert.ToDateTime(comp.TimeInAct)).LateT;
                    }
                    if (comp.EarlyOutAct > 0)
                    {
                        comp.EarlyRound = slablist.Find(e => Convert.ToDateTime(e.EarlyF) <= Convert.ToDateTime(comp.TimeOtAct) && Convert.ToDateTime(e.EarlyT) >= Convert.ToDateTime(comp.TimeOtAct)).EarlyDuration;
                        comp.OutRound = slablist.Find(e => Convert.ToDateTime(e.EarlyF) <= Convert.ToDateTime(comp.TimeOtAct) && Convert.ToDateTime(e.EarlyT) >= Convert.ToDateTime(comp.TimeOtAct)).EarlyF;
                    }
                }
                
                return Json(newlist);
            }
            catch (Exception ex)
            {
                return Json(ex.Message+" : "+ex.StackTrace);
                throw ex;
            }
        }
        public JsonResult GetApprovalStage(string empid)
        {
            try
            {
                return Json(0);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion
    }
}