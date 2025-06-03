using System;
using System.Collections.Generic;
using System.IO;
using System.Data;
using System.Data.Entity;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CMS.Models;

namespace CMS.Controllers
{
    public class TowingStickersController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: TowingStickers
        [Authorize]
        public ActionResult Index(string sortBy, string sortDirection, string searchTerm)
        {
            // Set default sort if not provided
            sortBy = string.IsNullOrEmpty(sortBy) ? "CreatedAt" : sortBy;
            sortDirection = string.IsNullOrEmpty(sortDirection) ? "desc" : sortDirection;

            ViewBag.SortBy = sortBy;
            ViewBag.SortDirection = sortDirection;
            ViewBag.SearchTerm = searchTerm;

            var stickers = db.TowingStickers.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                stickers = stickers.Where(s =>
                    s.TowingNumber.Contains(searchTerm) ||
                    s.VehicleNumber.Contains(searchTerm) ||
                    s.InsuredName.Contains(searchTerm) ||
                    s.PolicyNumber.Contains(searchTerm));
            }

            // Apply sorting
            bool isDescending = sortDirection == "desc";
            switch (sortBy)
            {
                case "VehicleNumber":
                    stickers = isDescending ? stickers.OrderByDescending(s => s.VehicleNumber) : stickers.OrderBy(s => s.VehicleNumber);
                    break;
                case "InsuredName":
                    stickers = isDescending ? stickers.OrderByDescending(s => s.InsuredName) : stickers.OrderBy(s => s.InsuredName);
                    break;
                case "PolicyNumber":
                    stickers = isDescending ? stickers.OrderByDescending(s => s.PolicyNumber) : stickers.OrderBy(s => s.PolicyNumber);
                    break;
                case "TowingNumber":
                    stickers = isDescending ? stickers.OrderByDescending(s => s.TowingNumber) : stickers.OrderBy(s => s.TowingNumber);
                    break;
                case "CreatedAt":
                default:
                    stickers = isDescending ? stickers.OrderByDescending(s => s.CreatedDate) : stickers.OrderBy(s => s.CreatedDate);
                    break;
            }

            return View(stickers.ToList());
        }




        // Filter by date and optionally download PDF
        public ActionResult FilterByDate(DateTime startDate, DateTime endDate, string actionType)
        {
            if (startDate > endDate)
            {
                TempData["ErrorMessage"] = "Start date cannot be after end date.";
                return RedirectToAction("Index");
            }

            endDate = endDate.AddDays(1).AddTicks(-1);

            var filteredStickers = db.TowingStickers
                .Where(t => t.CreatedDate >= startDate && t.CreatedDate <= endDate)
                .ToList();




            if (!filteredStickers.Any())
            {
                TempData["ErrorMessage"] = "No towing sticker records found within the selected date range.";
                return RedirectToAction("Index");
            }

            if (actionType == "preview")
            {
                Response.Headers.Add("Content-Disposition", "inline; filename=TowingStickers.pdf");
                return GeneratePdf(filteredStickers, true);
            }

            if (actionType == "download")
            {
                return GeneratePdf(filteredStickers, false);
            }




            ViewBag.Title = $"Towing Stickers from {startDate:yyyy MMM dd} to {endDate:yyyy MMM dd}";
            ViewBag.GeneratedTime = DateTime.Now;
            ViewBag.StartDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.ToString("yyyy-MM-dd");

            return View("preview", filteredStickers);
        }





        private ActionResult GeneratePdf(List<TowingSticker> stickers, bool previewMode = false)
        {
            using (var ms = new MemoryStream())
            {
                var document = new Document(PageSize.A4, 25, 25, 30, 30);
                var writer = PdfWriter.GetInstance(document, ms);
                writer.PageEvent = new PdfFooter();
                document.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
                var bodyFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

                document.Add(new Paragraph("Towing Stickers Report", titleFont));
                document.Add(new Paragraph($"Generated on: {DateTime.Now:dd MMM yyyy hh:mm tt}", bodyFont)
                {
                    Alignment = Element.ALIGN_RIGHT,
                    SpacingAfter = 15f
                });

                var table = new PdfPTable(5) { WidthPercentage = 100 };
                float[] widths = { 3f, 3f, 3f, 3f, 4f };
                table.SetWidths(widths);

                string[] headers = { "Towing Number", "Vehicle Number", "Insured Name", "Policy Number", "Created Date" };
                foreach (var header in headers)
                {
                    var cell = new PdfPCell(new Phrase(header, new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD, BaseColor.WHITE)))
                    {
                        BackgroundColor = new BaseColor(0, 102, 204),
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 5f
                    };
                    table.AddCell(cell);
                }

                foreach (var sticker in stickers)
                {
                    table.AddCell(new Phrase(sticker.TowingNumber, bodyFont));
                    table.AddCell(new Phrase(sticker.VehicleNumber, bodyFont));
                    table.AddCell(new Phrase(sticker.InsuredName, bodyFont));
                    table.AddCell(new Phrase(sticker.PolicyNumber, bodyFont));
                    table.AddCell(new Phrase(sticker.CreatedDate?.ToString("dd MMM yyyy hh:mm tt") ?? "", bodyFont));
                }

                document.Add(table);
                document.Close();

                var fileBytes = ms.ToArray();

                if (previewMode)
                {
                    return File(fileBytes, "application/pdf");
                }
                else
                {
                    return File(fileBytes, "application/pdf", "TowingStickers.pdf");
                }
            }
        }









        // PDF Footer class
        private class PdfFooter : PdfPageEventHelper
        {
            public override void OnEndPage(PdfWriter writer, Document document)
            {
                PdfPTable footer = new PdfPTable(2);
                footer.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                footer.DefaultCell.Border = Rectangle.NO_BORDER;

                footer.SetWidths(new float[] { 70f, 30f });

                Font footerFont = new Font(Font.FontFamily.HELVETICA, 8, Font.ITALIC, BaseColor.GRAY);

                PdfPCell leftCell = new PdfPCell(new Phrase("Powered by Unique Insurance-IT ", footerFont));
                leftCell.Border = Rectangle.NO_BORDER;
                leftCell.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell rightCell = new PdfPCell(new Phrase("Page " + writer.PageNumber, footerFont));
                rightCell.Border = Rectangle.NO_BORDER;
                rightCell.HorizontalAlignment = Element.ALIGN_RIGHT;

                footer.AddCell(leftCell);
                footer.AddCell(rightCell);

                // ✅ Write footer 30 units from bottom margin
                float footerY = document.BottomMargin - 10;

                // ✅ Adjust Y so it's within visible area
                footer.WriteSelectedRows(0, -1, document.LeftMargin, footerY + 30, writer.DirectContent);
            }
        }












        // GET: TowingStickers/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            TowingSticker towingSticker = db.TowingStickers.Find(id);
            if (towingSticker == null)
                return HttpNotFound();

            return View(towingSticker);
        }

        // GET: TowingStickers/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TowingStickers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,TowingNumber,VehicleNumber,InsuredName,PolicyNumber")] TowingSticker towingSticker)
        {
            if (ModelState.IsValid)
            {
                bool towingExists = db.TowingStickers.Any(t => t.TowingNumber == towingSticker.TowingNumber);
                bool vehicleExists = db.TowingStickers.Any(t => t.VehicleNumber == towingSticker.VehicleNumber);
                bool insuredExists = db.TowingStickers.Any(t => t.InsuredName == towingSticker.InsuredName);
                bool policyExists = db.TowingStickers.Any(t => t.PolicyNumber == towingSticker.PolicyNumber);

                if (towingExists) ModelState.AddModelError("TowingNumber", "This Towing Number already exists.");
                if (vehicleExists) ModelState.AddModelError("VehicleNumber", "This Vehicle Number already exists.");
                if (insuredExists) ModelState.AddModelError("InsuredName", "This Insured Name already exists.");
                if (policyExists) ModelState.AddModelError("PolicyNumber", "This Policy Number already exists.");

                if (!ModelState.IsValid)
                    return View(towingSticker);

                towingSticker.CreatedDate = DateTime.UtcNow;

                var newValue = $"TowingNumber: {towingSticker.TowingNumber}, VehicleNumber: {towingSticker.VehicleNumber}, InsuredName: {towingSticker.InsuredName}, PolicyNumber: {towingSticker.PolicyNumber}";
                var auditLog = new AuditLog
                {
                    UserId = User.Identity.Name,
                    ActionType = "Create",
                    AffectedTable = "TowingSticker",
                    OldValue = "",
                    NewValue = newValue,
                    Status = "Success",
                    CreatedAt = DateTime.Now
                };
                db.AuditLogs.Add(auditLog);
                db.TowingStickers.Add(towingSticker);
                TempData["Success"] = "Towing Sticker created successfully!";
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(towingSticker);
        }

        [HttpPost]
        public JsonResult CheckDuplicate(string TowingNumber, string VehicleNumber, string InsuredName, string PolicyNumber)
        {
            return Json(new
            {
                towingExists = db.TowingStickers.Any(t => t.TowingNumber == TowingNumber),
                vehicleExists = db.TowingStickers.Any(t => t.VehicleNumber == VehicleNumber),
                insuredExists = db.TowingStickers.Any(t => t.InsuredName == InsuredName),
                policyExists = db.TowingStickers.Any(t => t.PolicyNumber == PolicyNumber)
            });
        }

        // GET: TowingStickers/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var towingSticker = db.TowingStickers.Find(id);
            if (towingSticker == null)
                return HttpNotFound();

            return View(towingSticker);
        }

        // POST: TowingStickers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,TowingNumber,VehicleNumber,InsuredName,PolicyNumber")] TowingSticker towingSticker)
        {
            if (ModelState.IsValid)
            {
                if (db.TowingStickers.Any(t => t.TowingNumber == towingSticker.TowingNumber && t.Id != towingSticker.Id))
                    ModelState.AddModelError("TowingNumber", "Towing Number already exists.");

                if (db.TowingStickers.Any(t => t.VehicleNumber == towingSticker.VehicleNumber && t.Id != towingSticker.Id))
                    ModelState.AddModelError("VehicleNumber", "Vehicle Number already exists.");

                if (db.TowingStickers.Any(t => t.InsuredName== towingSticker.InsuredName && t.Id != towingSticker.Id))
                    ModelState.AddModelError("InsuredName", "Insured Name already exists.");

                if (db.TowingStickers.Any(t => t.PolicyNumber == towingSticker.PolicyNumber && t.Id != towingSticker.Id))
                    ModelState.AddModelError("PolicyNumber", "Policy Number already exists.");

                if (!ModelState.IsValid)
                    return View(towingSticker);

                var oldSticker = db.TowingStickers.AsNoTracking().FirstOrDefault(t => t.Id == towingSticker.Id);
                if (oldSticker == null)
                    return HttpNotFound();

                db.Entry(towingSticker).State = EntityState.Modified;
                db.SaveChanges();

                var newValue = $"TowingNumber: {towingSticker.TowingNumber}, VehicleNumber: {towingSticker.VehicleNumber}, InsuredName: {towingSticker.InsuredName}, PolicyNumber: {towingSticker.PolicyNumber}";
                var auditLog = new AuditLog
                {
                    UserId = User.Identity.Name,
                    ActionType = "Edit",
                    AffectedTable = "TowingSticker",
                    OldValue = $"TowingNumber: {oldSticker.TowingNumber}, VehicleNumber: {oldSticker.VehicleNumber}, InsuredName: {oldSticker.InsuredName}, PolicyNumber: {oldSticker.PolicyNumber}",
                    NewValue = newValue,
                    Status = "Success",
                    CreatedAt = DateTime.Now
                };
                db.AuditLogs.Add(auditLog);
                db.SaveChanges();
                TempData["Success"] = "Towing Sticker updated successfully!";
                return RedirectToAction("Index");
            }

            return View(towingSticker);
        }

        // GET: TowingStickers/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            TowingSticker towingSticker = db.TowingStickers.Find(id);
            if (towingSticker == null)
                return HttpNotFound();

            return View(towingSticker);
        }

        // POST: TowingStickers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            TowingSticker towingSticker = db.TowingStickers.Find(id);
            if (towingSticker == null)
            {
                return HttpNotFound();
            }

            //db.Staffs.Remove(staff);
            //db.SaveChanges();
            string oldValues = $"TowingNumber: {towingSticker.TowingNumber}, VehicleNumber: {towingSticker.VehicleNumber}, InsuredName: {towingSticker.InsuredName}, PolicyNumber:{towingSticker.PolicyNumber}";


            db.TowingStickers.Remove(towingSticker);
            db.SaveChanges();


            var auditLog = new AuditLog
            {
                UserId = User.Identity.Name,
                ActionType = "Delete",
                AffectedTable = "TowingSticker",
                OldValue = oldValues, /*$"TowingNumber: {oldSticker.TowingNumber}, VehicleNumber: {oldSticker.VehicleNumber}, InsuredName: {oldSticker.InsuredName}, PolicyNumber: {oldSticker.PolicyNumber}",*/
                NewValue = oldValues,
                Status = "Success",
                CreatedAt = DateTime.Now
            };
            db.AuditLogs.Add(auditLog);
            TempData["Success"] = "Towing Sticker deleted successfully!";
            db.SaveChanges();












            return RedirectToAction("Index");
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
