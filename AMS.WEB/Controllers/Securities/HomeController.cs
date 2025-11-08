using AMS.DATA;
using AMS.DATA.Securities;
using AMS.MANAGER.Securities;
using AMS.MODEL.Securities;
using AMS.MODEL.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AMS.WEB.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDefaultManager defaultManager;
        private readonly ILeftMenuManager leftMenu;
        public HomeController()
        {
            defaultManager=new LeftMenuManager();
            leftMenu=new LeftMenuManager();    
        }
        public ActionResult Home()
        {            
            return View();
        }
        public JsonResult LeftMenuString()
        {
            return Json(leftMenus());
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        string leftMenus()
        {
            try
            {                
                ViewLeftMenu menu = leftMenu.GetObject();

                var appSettings = String.Empty;
                //appSettings = ConfigurationManager.AppSettings.GetValues(ConfigurationManager.AppSettings.GetKey(4))+"/";
                //appSettings = ConfigurationManager.AppSettings["url"];
                string htmLM = String.Empty;
                string hrf = String.Empty;

                htmLM += "<ul class='nav nav-list' style='top: 0px;'>";
                htmLM += "<li class='active'>" +
                        "<a href='#'>" +
                            "<i class='menu-icon fa fa-tachometer'></i>" +
                            "<span class='menu-text'> Menu </span>" +
                        "</a>" +

                        "<b class='arrow'></b>" +
                    "</li>";

                foreach(var module in menu.Modules)
                {
                    htmLM += "<li class=''>" +
                   "<a href='#' class='dropdown-toggle'>" +
                       "<i class='menu-icon fa " + module.IconName + "'></i>" +
                       "<span class='menu-text'>";
                    htmLM += module.DisplayName;
                                       

                    htmLM += "</span>" +
                            "<b class='arrow fa fa-angle-down'></b>" +
                        "</a>" +
                        "<b class='arrow'></b>";
                    if (menu.Actions.Where(e => e.ModuleId == module.ModuleId).Count() == 0)
                    {
                        htmLM += "</li>";
                        continue;
                    }
                    htmLM += "<ul class='submenu'>";

                    foreach(var leftmenu in menu.Actions.Where(e => e.ModuleId == module.ModuleId && e.IsVisible==true))
                    {
                        if (leftmenu.ActionId == leftmenu.ParentId)
                        {
                            if (leftmenu.ActionName != null)
                            {
                                hrf = "<a href='/" + appSettings + leftmenu.ControllerName + "/" + leftmenu.ActionName + "'>";
                                htmLM += "<li class=''>" +
                                hrf +
                                    "<i class='menu-icon fa fa-file-text-o red'></i>";
                                htmLM += leftmenu.DisplayName;
                                htmLM += "</span>" +//</span>
                                "<b class=''></b>" +  //arrow fa fa-angle-down
                            "</a>" +
                            "<b class=''></b>"; //arrow
                            }
                            else
                            {
                                hrf = "<a href='#' class='dropdown-toggle'>";

                                htmLM += "<li class=''>" +
                                    hrf +
                                        "<i class='menu-icon fa fa-folder-open-o red'></i>";
                                htmLM += leftmenu.DisplayName;
                                htmLM += "</span>" +
                                "<b class='arrow fa fa-angle-down'></b>" +
                            "</a>" +
                            "<b class='arrow'></b>";
                                htmLM += "<ul class='submenu'>";

                                foreach (var leftmenusub in menu.Actions.Where(e => e.ModuleId == module.ModuleId && e.IsVisible==true).Where(e=>e.ParentId==leftmenu.ParentId))
                                {
                                    if (leftmenusub.ActionId.ToString() != leftmenusub.ParentId.ToString())
                                    {
                                        htmLM +=
                                        "<li class=''>" +
                                            "<a href='/" + appSettings + leftmenusub.ControllerName + "/" + leftmenusub.ActionName + "'>" +
                                                "<i class='menu-icon fa fa-file-text-o red'></i>" +
                                                leftmenusub.DisplayName +
                                            "</a>" +

                                            "<b class='arrow'></b>" +
                                        "</li>";
                                    }
                                }
                                htmLM += "</ul>";
                            }
                        }
                    }
                    htmLM += "</ul>";
                    htmLM += "</li>";
                }
                htmLM += "</ul>";

                return htmLM;
                
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}