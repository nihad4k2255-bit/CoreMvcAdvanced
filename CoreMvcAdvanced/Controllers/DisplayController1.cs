using CoreMvcAdvanced.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreMvcAdvanced.Controllers
{
    public class DisplayController1 : Controller
    {
        StudentDB dbobj = new StudentDB();
        public IActionResult DisplayAll_Pageload()
        {
            List<InsertCls> getalldata = dbobj.DisplayAll();
            ViewBag.userdetails = getalldata;
            return View();
        }
    }
}
