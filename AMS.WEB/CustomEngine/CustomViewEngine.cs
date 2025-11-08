using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AMS.WEB.CustomEngine
{
    public class CustomViewEngine: RazorViewEngine
    {
        public CustomViewEngine()
        {
            ViewLocationFormats = new[] {
                "~/Views/{1}/{0}.cshtml",
                "~/Views/{1}/{0}.vbhtml",
                "~/Views/Securities/{1}/{0}.cshtml",
                "~/Views/Settings/{1}/{0}.cshtml",
                "~/Views/Form/{1}/{0}.cshtml",
                "~/Views/Default/{1}/{0}.cshtml",
                "~/Views/Report/{1}/{0}.cshtml",
                "~/Views/Shared/{0}.cshtml",
                "~/Views/Shared/{0}.vbhtml",
            };
        }
    }
}