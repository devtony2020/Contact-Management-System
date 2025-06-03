using CMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity.SqlServer;
using System.Web;
using System.Web.Mvc;

namespace CMS.Controllers
{
    public class HomeController : Controller


       
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public IEnumerable<object> TowingStickers { get; private set; }

        [Authorize]
        public ActionResult Index()
        { 

            //Counting of Total Staff in both agency/branch
            ViewBag.Staffs = db.Staffs.Count();

            //Counting of Towing Stickers
            ViewBag.TowingStickers = db.TowingStickers.Count();

            //Counting of Total Staff in Branches
            ViewBag.Branches = db.Branches.Count();

            //Counting of Total Staff in Agencies
            ViewBag.Agencies = db.Agencies.Count();

            //Counting of Staff in for particular branches
            ViewBag.StaffCountHD = db.Staffs.Count(s => s.BranchID == 11);
            ViewBag.StaffCountTA = db.Staffs.Count(s => s.BranchID == 5);
            ViewBag.StaffCountK = db.Staffs.Count(s => s.BranchID == 3 );
            ViewBag.StaffCountS = db.Staffs.Count(s => s.BranchID == 9);
            ViewBag.StaffCountL = db.Staffs.Count(s => s.BranchID == 10);



            ////Counting of Staff in for particular agencies
            //ViewBag.StaffCountOT = db.Staffs.Count(s => s.BranchID == 3);
            //ViewBag.StaffCountDVLA = db.Staffs.Count(s => s.BranchID == 11);
            //ViewBag.StaffCountKDVLA = db.Staffs.Count(s => s.BranchID == 3);
            //ViewBag.StaffCountSMS = db.Staffs.Count(s => s.BranchID == 9);
            //ViewBag.StaffCountH = db.Staffs.Count(s => s.BranchID == 11);



            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}