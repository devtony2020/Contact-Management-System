using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using CMS.Models;

namespace CMS.Controllers
    
{
    public class StaffsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();


        [Authorize]

        public ActionResult ExportPdf(string sortOrder = "branchAsc", bool preview = false, string filter = null)
        {
            var staffList = db.Staffs.Include(s => s.Agency).Include(s => s.Branch).AsQueryable();
           

            // Apply filter based on unified 'filter' format (e.g., branch_2 or agency_5)
            if (!string.IsNullOrEmpty(filter))
            {
                if (filter.StartsWith("branch_"))
                {
                    int branchId = int.Parse(filter.Replace("branch_", ""));
                    staffList = staffList.Where(s => s.BranchID == branchId);
                }
                else if (filter.StartsWith("agency_"))
                {
                    int agencyId = int.Parse(filter.Replace("agency_", ""));
                    staffList = staffList.Where(s => s.AgencyID == agencyId);
                }
            }

            // Sorting logic
            switch (sortOrder)
            {
                case "branchAsc":
                    staffList = staffList.OrderBy(s =>
                        s.Agency != null ? s.Agency.AgencyName :
                        s.Branch != null ? s.Branch.BranchName : "Unknown");
                    break;
                case "branchDesc":
                    staffList = staffList.OrderByDescending(s =>
                        s.Agency != null ? s.Agency.AgencyName :
                        s.Branch != null ? s.Branch.BranchName : "Unknown");
                    break;
                case "nameAsc":
                    staffList = staffList.OrderBy(s => s.StaffName);
                    break;
                case "nameDesc":
                    staffList = staffList.OrderByDescending(s => s.StaffName);
                    break;
                case "contactAsc":
                    staffList = staffList.OrderBy(s => s.Contact);
                    break;
                case "contactDesc":
                    staffList = staffList.OrderByDescending(s => s.Contact);
                    break;
                case "emailAsc":
                    staffList = staffList.OrderBy(s => s.Email);
                    break;
                case "emailDesc":
                    staffList = staffList.OrderByDescending(s => s.Email);
                    break;
                default:
                    staffList = staffList.OrderBy(s =>
                        s.Agency != null ? s.Agency.AgencyName :
                        s.Branch != null ? s.Branch.BranchName : "Unknown");
                    break;
            }

            // Generate PDF
            var document = new Document(PageSize.A4, 25, 25, 30, 30);
            var memoryStream = new MemoryStream();
            PdfWriter.GetInstance(document, memoryStream);

            document.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
            document.Add(new Paragraph("Staff Report", titleFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 10f });

            var dateFont = FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 10, BaseColor.DARK_GRAY);
            document.Add(new Paragraph("Generated on: " + DateTime.Now.ToString("MMMM dd, yyyy HH:mm:ss"), dateFont)
            {
                Alignment = Element.ALIGN_RIGHT,
                SpacingAfter = 15f
            });

            var table = new PdfPTable(4) { WidthPercentage = 100 };
            float[] widths = { 2f, 2.5f, 2f, 3f };
            table.SetWidths(widths);

            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.WHITE);
            BaseColor headerBg = new BaseColor(64, 128, 255);
            string[] headers = { "Branch/Agency", "Name", "Contact", "Email" };

            foreach (var header in headers)
            {
                var cell = new PdfPCell(new Phrase(header, headerFont))
                {
                    BackgroundColor = headerBg,
                    Padding = 5,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                table.AddCell(cell);
            }

            var rowFont = FontFactory.GetFont(FontFactory.HELVETICA, 11, BaseColor.BLACK);
            foreach (var staff in staffList)
            {
                string location = staff.Agency != null ? $"{staff.Agency.AgencyName} (Agency)" :
                                  staff.Branch != null ? $"{staff.Branch.BranchName} (Branch)" : "Unknown";

                table.AddCell(new PdfPCell(new Phrase(location, rowFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(staff.StaffName, rowFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(staff.Contact, rowFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(staff.Email, rowFont)) { Padding = 5 });
            }

            document.Add(table);

            var footerFont = FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 9, BaseColor.GRAY);
            document.Add(new Paragraph("Powered by Unique Insurance-IT", footerFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingBefore = 15f
            });

            document.Close();
            byte[] fileBytes = memoryStream.ToArray();

            return preview
                ? File(fileBytes, "application/pdf")
                : File(fileBytes, "application/pdf", "StaffDirectory_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");
        }



        // GET: Staffs
        //public ActionResult Index()
        //{
        //    var staffs = db.Staffs.Include(s => s.Agency).Include(s => s.Branch);
        //    return View(staffs.ToList());
        //}




        public ActionResult Index(string filter)
        {
            var staffs = db.Staffs.Include(s => s.Branch).Include(s => s.Agency);

            if (!string.IsNullOrEmpty(filter))
            {
                if (filter.StartsWith("branch_"))
                {
                    int branchId = int.Parse(filter.Replace("branch_", ""));
                    staffs = staffs.Where(s => s.BranchID == branchId);
                }
                else if (filter.StartsWith("agency_"))
                {
                    int agencyId = int.Parse(filter.Replace("agency_", ""));
                    staffs = staffs.Where(s => s.AgencyID == agencyId);
                }
            }

            ViewBag.Branches = db.Branches.ToList();
            ViewBag.Agencies = db.Agencies.ToList();
            return View(staffs.ToList());
        }














        // GET: Staffs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Staff staff = db.Staffs.Find(id);
            if (staff == null)
                return HttpNotFound();

            return View(staff);
        }

        // GET: Staffs/Create
        public ActionResult Create()
        {
            PopulateStaffLocationDropdown();
            return View();
        }

        // POST: Staffs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "StaffID,StaffName,Contact,Email")] Staff staff, string StaffLocation)
        {
            if (SetStaffLocation(staff, StaffLocation) && ModelState.IsValid)
            {
                db.Staffs.Add(staff);
                db.SaveChanges();

                // ✅ Audit log for creation (without removed fields)
                var audit = new AuditLog
                {
                    UserId = User.Identity.Name ?? "Unknown",
                    ActionType = "Create",
                    AffectedTable = "Staff",
                    NewValue = $"Full Name: {staff.StaffName}, Email Address: {staff.Email}, Contact: {staff.Contact}",
                    Status = "Success",
                    CreatedAt = DateTime.Now
                };
                db.AuditLogs.Add(audit);
                db.SaveChanges();

                TempData["Success"] = "Staff added successfully!";
                return RedirectToAction("Index");
            }

            PopulateStaffLocationDropdown();
            return View(staff);
        }

        // GET: Staffs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Staff staff = db.Staffs.Find(id);
            if (staff == null)
                return HttpNotFound();

            PopulateStaffLocationDropdown(staff);
            return View(staff);
        }

        // POST: Staffs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "StaffID,StaffName,Contact,Email")] Staff staff, string StaffLocation)
        {
            var existingStaff = db.Staffs.AsNoTracking().FirstOrDefault(s => s.StaffID == staff.StaffID);

            if (existingStaff == null)
            {
                return HttpNotFound();
            }

            if (SetStaffLocation(staff, StaffLocation) && ModelState.IsValid)
            {
                db.Entry(staff).State = EntityState.Modified;
                db.SaveChanges();

                // 🔍 Build change log (only log changed fields)
                string oldBranchName = existingStaff.BranchID !=0
                 ? db.Branches.FirstOrDefault(b => b.BranchID == existingStaff.BranchID)?.BranchName ?? "N/A"
                : "N/A";

                string newBranchName = staff.BranchID !=0
                    ? db.Branches.FirstOrDefault(b => b.BranchID == staff.BranchID)?.BranchName ?? "N/A"
                    : "N/A";

                string oldAgencyName = existingStaff.AgencyID.HasValue
                    ? db.Agencies.FirstOrDefault(a => a.AgencyID == existingStaff.AgencyID)?.AgencyName ?? "N/A"
                    : "N/A";

                string newAgencyName = staff.AgencyID.HasValue
                    ? db.Agencies.FirstOrDefault(a => a.AgencyID == staff.AgencyID)?.AgencyName ?? "N/A"
                    : "N/A";

                List<string> changes = new List<string>();

                if (existingStaff.StaffName != staff.StaffName)
                    changes.Add($"Name changed: '{existingStaff.StaffName}' → '{staff.StaffName}'");

                if (existingStaff.Email != staff.Email)
                    changes.Add($"Email changed: '{existingStaff.Email}' → '{staff.Email}'");

                if (existingStaff.Contact != staff.Contact)
                    changes.Add($"Contact changed: '{existingStaff.Contact}' → '{staff.Contact}'");

                if (existingStaff.BranchID != staff.BranchID)
                    changes.Add($"Branch changed: '{oldBranchName}' → '{newBranchName}'");

                if (existingStaff.AgencyID != staff.AgencyID)
                    changes.Add($"Agency changed: '{oldAgencyName}' → '{newAgencyName}'");

                string changeSummary = changes.Count > 0 ? string.Join(", ", changes) : "No changes detected";



                // 📝 Save audit log
                var audit = new AuditLog
                {
                    UserId = User.Identity.Name ?? "Unknown",
                    ActionType = "Update",
                    AffectedTable = "Staff",
                    OldValue = $"Name: {existingStaff.StaffName}",
                    NewValue = changeSummary,
                    Status = "Success",
                    CreatedAt = DateTime.Now
                };
                db.AuditLogs.Add(audit);
                db.SaveChanges();

                TempData["Success"] = "Staff updated successfully!";
                return RedirectToAction("Index");
            }

            PopulateStaffLocationDropdown(staff);
            return View(staff);
        }





        // GET: Staffs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Staff staff = db.Staffs.Find(id);
            if (staff == null)
                return HttpNotFound();

            return View(staff);
        }

        // POST: Staffs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            


            Staff staff = db.Staffs.Find(id);
            if (staff == null)
            {
                return HttpNotFound();
            }

            //db.Staffs.Remove(staff);
            //db.SaveChanges();
            string oldValues = $"Name: {staff.StaffName}, Email: {staff.Email}, Contact: {staff.Contact}";

            db.Staffs.Remove(staff);
            db.SaveChanges();

            // ✅ Audit log for deletion (without removed fields)
            var audit = new AuditLog
            {
                UserId = User.Identity.Name ?? "Unknown",
                ActionType = "Delete",
                AffectedTable = "Staff",
                OldValue = oldValues /*$"Name: {staff.StaffName}, Email: {staff.Email}, Contact: {staff.Contact}"*/,
                Status = "Success",
                CreatedAt = DateTime.Now
            };
            db.AuditLogs.Add(audit);
            db.SaveChanges();

            TempData["Success"] = "Staff deleted successfully!";
            return RedirectToAction("Index");
        }

        // Helper: Populate the dropdown
        private void PopulateStaffLocationDropdown(Staff staff = null)
        {
            var branchOptions = db.Branches.Select(b => new SelectListItem
            {
                Text = b.BranchName + " (Branch)",
                Value = "B_" + b.BranchID
            }).ToList();

            var agencyOptions = db.Agencies.Include(a => a.Branch).Select(a => new SelectListItem
            {
                Text = a.AgencyName + " (Office under " + a.Branch.BranchName + ")",
                Value = "A_" + a.AgencyID
            }).ToList();

            var combined = branchOptions.Concat(agencyOptions).ToList();
            string selectedValue = staff?.AgencyID != null ? $"A_{staff.AgencyID}" : $"B_{staff?.BranchID}";

            ViewBag.StaffLocationOptions = new SelectList(combined, "Value", "Text", selectedValue);
        }

        // Helper: Set staff location based on selection
        private bool SetStaffLocation(Staff staff, string location)
        {
            if (string.IsNullOrEmpty(location)) return false;

            if (location.StartsWith("B_"))
            {
                staff.BranchID = int.Parse(location.Substring(2));
                staff.AgencyID = null;
            }
            else if (location.StartsWith("A_"))
            {
                int agencyId = int.Parse(location.Substring(2));
                var agency = db.Agencies.Include(a => a.Branch).FirstOrDefault(a => a.AgencyID == agencyId);
                if (agency == null) return false;

                staff.AgencyID = agencyId;
                staff.BranchID = agency.BranchID;
            }

            return true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
