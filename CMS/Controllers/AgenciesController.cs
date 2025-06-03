using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CMS.Models;

namespace CMS.Controllers
{
    public class AgenciesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Agencies
        [Authorize]
        public ActionResult Index(string sortOrder)
        {
            ViewBag.CurrentSort = sortOrder;

            var agencies = db.Agencies.Include(a => a.Branch);

            // Default sort order
            if (string.IsNullOrEmpty(sortOrder))
            {
                sortOrder = "date_desc";
            }

            switch (sortOrder)
            {
                case "date_desc":
                    agencies = agencies.OrderByDescending(a => a.CreatedAt);
                    break;
                case "date_asc":
                    agencies = agencies.OrderBy(a => a.CreatedAt);
                    break;
                case "name_asc":
                    agencies = agencies.OrderBy(a => a.AgencyName);
                    break;
                case "name_desc":
                    agencies = agencies.OrderByDescending(a => a.AgencyContact);
                    break;


                case "secondary_desc":
                    agencies = agencies.OrderByDescending(a => a.SecondaryContact);
                    break;


                default:
                    agencies = agencies.OrderByDescending(a => a.CreatedAt);
                    break;
            }

            return View(agencies.ToList());
        }


        // GET: Agencies/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Agency agency = db.Agencies.Find(id);
            if (agency == null)
            {
                return HttpNotFound();
            }
            return View(agency);
        }

        // GET: Agencies/Create
        public ActionResult Create()
        {
            ViewBag.BranchID = new SelectList(db.Branches, "BranchID", "BranchName");
            return View();
        }

        // POST: Agencies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "AgencyID,AgencyName,AgencyContact,SecondaryContact,BranchID")] Agency agency)
        {
            if (ModelState.IsValid)
            {

                agency.CreatedAt = DateTime.UtcNow;
                db.Agencies.Add(agency);
                db.SaveChanges();


                // Create Audit Log for the creation
                var newValue = $"Name: {agency.AgencyName}, Contact: {agency.AgencyContact}, Branch: {agency.BranchID}";
                var auditLog = new AuditLog
                {
                    UserId = User.Identity.Name,
                    ActionType = "Create",
                    AffectedTable = "Agency",
                    OldValue = "",
                    NewValue = newValue,
                    Status = "Success",
                    CreatedAt = DateTime.UtcNow
                };
                db.AuditLogs.Add(auditLog);

                db.SaveChanges();
                TempData["Success"] = "Agency created successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.BranchID = new SelectList(db.Branches, "BranchID", "BranchName", agency.BranchID);
            return View(agency);
        }

        // GET: Agencies/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Agency agency = db.Agencies.Find(id);
            if (agency == null)
            {
                return HttpNotFound();
            }

            // Populate the Branches for the dropdown
            ViewBag.BranchID = new SelectList(db.Branches, "BranchID", "BranchName", agency.BranchID);
            return View(agency);
        }

        // POST: Agencies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "AgencyID,AgencyName,AgencyContact,SecondaryContact,BranchID")] Agency agency)
        {
            if (ModelState.IsValid)
            {
                var oldAgency = db.Agencies.AsNoTracking().FirstOrDefault(a => a.AgencyID == agency.AgencyID);
                if (oldAgency == null)
                    return HttpNotFound();

                string oldBranchName = db.Branches.FirstOrDefault(b => b.BranchID == oldAgency.BranchID)?.BranchName ?? "N/A";
                string newBranchName = db.Branches.FirstOrDefault(b => b.BranchID == agency.BranchID)?.BranchName ?? "N/A";

                List<string> oldValues = new List<string>();
                List<string> newValues = new List<string>();

                if (oldAgency.AgencyName != agency.AgencyName)
                {
                    oldValues.Add($"Name: {oldAgency.AgencyName}");
                    newValues.Add($"Name changed: '{oldAgency.AgencyName}' → '{agency.AgencyName}'");
                }

                if (oldAgency.AgencyContact != agency.AgencyContact)
                {
                    oldValues.Add($"Contact: {oldAgency.AgencyContact}");
                    newValues.Add($"Contact changed: '{oldAgency.AgencyContact}' → '{agency.AgencyContact}'");
                }

                if (oldAgency.SecondaryContact != agency.SecondaryContact)
                {
                    oldValues.Add($"SecondaryContact: {oldAgency.SecondaryContact}");
                    newValues.Add($"SecondaryContact changed: '{oldAgency.SecondaryContact}' → '{agency.SecondaryContact}'");
                }


                if (oldAgency.BranchID != agency.BranchID)
                {
                    oldValues.Add($"Branch: {oldBranchName}");
                    newValues.Add($"Branch changed: '{oldBranchName}' → '{newBranchName}'");
                }

                if (newValues.Count > 0)
                {
                    var audit = new AuditLog
                    {
                        UserId = User.Identity.Name ?? "Unknown",
                        ActionType = "Update",
                        AffectedTable = "Agency",
                        OldValue = string.Join(", ", oldValues),
                        NewValue = string.Join(", ", newValues),
                        Status = "Success",
                        CreatedAt = DateTime.UtcNow
                    };
                    db.AuditLogs.Add(audit);
                    db.SaveChanges();
                }

                db.Entry(agency).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Success"] = "Agency updated successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.BranchID = new SelectList(db.Branches, "BranchID", "BranchName", agency.BranchID);
            return View(agency);
        }



        // GET: Agencies/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Agency agency = db.Agencies.Find(id);
            if (agency == null)
            {
                return HttpNotFound();
            }
            return View(agency);
        }

        // POST: Agencies/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int AgencyID)
        {
            // Find the agency by its ID
            Agency agency = db.Agencies.Find(AgencyID);
            if (agency != null)
            {
                // Get the branch name, default to "N/A" if not found
                string branchName = db.Branches.FirstOrDefault(b => b.BranchID == agency.BranchID)?.BranchName ?? "N/A";

                // Prepare the audit log entry
                string oldValue = $"Name: {agency.AgencyName}, Contact: {agency.AgencyContact}, SecondaryContact: {agency.SecondaryContact} ,Branch: {branchName}";

                var auditLog = new AuditLog
                {
                    UserId = User.Identity.Name, // Get the current user
                    ActionType = "Delete", // Action performed
                    AffectedTable = "Agency", // Table affected
                    OldValue = oldValue, // Old values of the record
                    NewValue = "", // No new value as it's a delete
                    Status = "Success", // Status of the action
                    CreatedAt = DateTime.UtcNow // Timestamp
                };

                // Add the audit log to the database
                db.AuditLogs.Add(auditLog);

                // Remove the agency from the database
                db.Agencies.Remove(agency);

                // Commit changes to the database
                db.SaveChanges();

                // Set a success message
                TempData["Success"] = "Agency deleted successfully!";
            }
            else
            {
                // Handle case where agency is not found
                TempData["Error"] = "Agency not found!";
            }

            // Redirect to the Index action (list of agencies)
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
