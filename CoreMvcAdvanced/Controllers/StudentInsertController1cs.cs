using CoreMvcAdvanced.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Hosting.Internal;

namespace CoreMvcAdvanced.Controllers
{
    public class StudentInsertController1cs : Controller
    {
        StudentDB dbobj = new StudentDB();
        private object _hostingEnvironment;
        private object? hostingEnvironment;
        private readonly IWebHostEnvironment _hostingEnvoiroment;
        private readonly StudentDB _studentDB;

        public StudentInsertController1cs(IWebHostEnvironment hostEnvironment, StudentDB dbobj)
        {
            _hostingEnvironment = hostingEnvironment;
            _studentDB = dbobj;
        }

        public IActionResult InserLoad()
        {
            //Dropdownlist
            List<Stclass> stList = _studentDB.Selectstaes();
            ViewBag.Selstates = SelectList(stList, "stId", "stName");
            InsertCls user = new InsertCls();
            user.MyFavoriteQual = getQualificationDate();
            return View();
        }

        public List<CheckBoxListHelper>? getQualificationDate()
        {
            List<CheckBoxListHelper> sts = new List<CheckBoxListHelper>()
           {
               new CheckBoxListHelper {Value="SSLC",Text="SSLC",IsChecked=true},
               new CheckBoxListHelper {Value="PLUS TWO",Text="PLUS TWO",IsChecked=false},
               new CheckBoxListHelper {Value="BCA",Text="BCA",IsChecked=false},
               new CheckBoxListHelper {Value="MCA",Text="MCA",IsChecked=false},
               new CheckBoxListHelper {Value="BTECH",Text="BETECH",IsChecked=false},
           };
            return sts;
  
        }

        [HttpPost]
        public IActionResult Insert_click(InsertCls obcls, IFormFile SingleFile)
        {
            try
            {
                if (SingleFile != null && SingleFile.Length > 0)
                {
                    string webRootPath = ((IWebHostEnvironment)_hostingEnvironment).WebRootPath;
                    string uploadFolder = Path.Combine(webRootPath, "Photos");
                    string uniqueFileName =
                        Guid.NewGuid().ToString() + "_" + Path.GetFileName(SingleFile.FileName);
                    string filePath = Path.Combine(uploadFolder, uniqueFileName);
                    obcls.sphoto = "/Photos/" + uniqueFileName;
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        SingleFile.CopyTo(stream);
                    }
                }
                obcls.MyFavoriteQual = getQualificationData();
                var quid = string.Join(",", obcls.selectedQual ?? Array.Empty<string>());
                obcls.Qual = quid;
                string resp = _studentDB.InsertFn(obcls);
                TempData["msg"] = resp;
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("InsertLoad");
        }

        public JsonResult GetDistricts(int stateId)
{
    var districts = GetDistrictsByStateId(stateId);
    return Json(districts);
}

private List<SelectListItem> GetDistrictsByStateId(int stateId)
{
    var dists = _studentDB.Selectdistricts(stateId);
    var districtsbystate = dists.Select(a => new SelectListItem()
    { Value = a.dId.ToString(), Text = a.dName }).ToList();
    return districtsbystate;
}
        private List<CheckBoxListHelper>? getQualificationData()
        {
            throw new NotImplementedException();
        }

        private dynamic SelectList(List<Stclass> stList, string v1, string v2)
        {
            throw new NotImplementedException();
        }

       
    }
}
