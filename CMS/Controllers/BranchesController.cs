using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CMS.Models;

namespace CMS.Controllers
{
    public class BranchesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        [Authorize]
        // GET: Branches
        public ActionResult Index(string sortOrder)
        {
            ViewBag.CurrentSort = sortOrder;

            var branches = db.Branches.Include(b => b.Agencies);

            // Default sort order
            if (string.IsNullOrEmpty(sortOrder))
            {
                sortOrder = "date_desc";
            }

            switch (sortOrder)
            {
                case "date_desc":
                    branches = branches.OrderByDescending(b => b.CreatedAt);
                    break;
                case "date_asc":
                    branches = branches.OrderBy(b => b.CreatedAt);
                    break;
                case "name_asc":
                    branches = branches.OrderBy(b => b.BranchName);
                    break;
                case "name_desc":
                    branches = branches.OrderByDescending(b => b.BranchContact);
                    break;

                case "secondary_asc":
                    branches = branches.OrderByDescending(b => b.SecondaryContact);
                    break;

                default:
                    branches = branches.OrderByDescending(b => b.CreatedAt);
                    break;
            }

            return View(branches.ToList());
        }



        // GET: Branches/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Branch branch = db.Branches.Find(id);
            if (branch == null)
            {
                return HttpNotFound();
            }
            return View(branch);
        }

        // GET: Branches/Create
        [Authorize(Roles = "Admin")] //Only Admins can create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Branches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "BranchID,BranchName,BranchContact, SecondaryContact")] Branch branch)
        {
            if (ModelState.IsValid)
            {
                branch.CreatedAt = DateTime.UtcNow;
                db.Branches.Add(branch);
                db.SaveChanges();

                var audit = new AuditLog
                {
                    UserId = User.Identity.Name ?? "Unknown",
                    ActionType = "Create",
                    AffectedTable = "Branch",
                    NewValue = $"BranchName: {branch.BranchName}, Contact: {branch.BranchContact}, SecondaryContact: { branch.SecondaryContact}",
                    Status = "Success",
                    CreatedAt = DateTime.UtcNow
                };
                db.AuditLogs.Add(audit);
                db.SaveChanges();

                TempData["Success"] = "Branch created successfully!";
                return RedirectToAction("Index");
            }

            return View(branch);
        }


        // GET: Branches/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Branch branch = db.Branches.Find(id);
            if (branch == null)
            {
                return HttpNotFound();
            }
            return View(branch);
        }

      
        // POST: Branches/Edit/5
       [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit([Bind(Include = "BranchID,BranchName,BranchContact, SecondaryContact")] Branch branch)
    {
    if (ModelState.IsValid)
    {
        var existingBranch = db.Branches.AsNoTracking().FirstOrDefault(b => b.BranchID == branch.BranchID);
        if (existingBranch == null)
        {
            return HttpNotFound();
        }

        List<string> changes = new List<string>();

        if (existingBranch.BranchName != branch.BranchName)
            changes.Add($"Branch Name changed: '{existingBranch.BranchName}' → '{branch.BranchName}'");

        if (existingBranch.BranchContact != branch.BranchContact)
            changes.Add($"Contact changed: '{existingBranch.BranchContact}' → '{branch.BranchContact}'");

        if (existingBranch.SecondaryContact != branch.SecondaryContact)
            changes.Add($"SecondaryContact changed: '{existingBranch.SecondaryContact}' → '{branch.SecondaryContact}'");

                if (changes.Count == 0)
        {
            TempData["Info"] = "No changes detected.";
            return RedirectToAction("Index");
        }

        // Update the branch
        db.Entry(branch).State = EntityState.Modified;
              
                db.SaveChanges();

        // Save a clear audit log
        var audit = new AuditLog
        {
            UserId = User.Identity.Name ?? "Unknown",
            ActionType = "Update",
            AffectedTable = "Branch",
            OldValue = string.Join("; ", changes.Select(c => c.Split('→')[0].Trim())),
            NewValue = string.Join("; ", changes),
            Status = "Success",
            CreatedAt = DateTime.UtcNow
        };
        db.AuditLogs.Add(audit);
        db.SaveChanges();

        TempData["Success"] = "Branch updated successfully!";
        return RedirectToAction("Index");
    }

    return View(branch);
}






        // GET: Branches/Delete/5
        [Authorize(Roles = "Admin")] //Only Admins can create
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Branch branch = db.Branches.Find(id);
            if (branch == null)
            {
                return HttpNotFound();
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_DeletePartial", branch); // You can create a partial view for delete confirmation
            }

            return View(branch);
        }


        // POST: Branches/DeleteConfirmed/5 (For AJAX delete)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int BranchID)
        {
            Branch branch = db.Branches.Find(BranchID);
            if (branch != null)
            {
                string oldValue = $"BranchID: {branch.BranchID}, Name: {branch.BranchName}, Contact: {branch.BranchContact}, SecondaryContact: {branch.SecondaryContact}";

                db.Branches.Remove(branch);
                db.SaveChanges();

                var audit = new AuditLog
                {
                    UserId = User.Identity.Name ?? "Unknown",
                    ActionType = "Delete",
                    AffectedTable = "Branch",
                    OldValue = oldValue,
                    NewValue = null,
                    Status = "Success",
                    CreatedAt = DateTime.UtcNow
                };
                db.AuditLogs.Add(audit);
                db.SaveChanges();
            }

            TempData["Success"] = "Branch deleted successfully!";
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
