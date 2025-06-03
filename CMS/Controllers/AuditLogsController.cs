using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using PagedList;
using CMS.Models;

namespace CMS.Controllers
{
    public class AuditLogsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

       
        // GET: AuditLogs
        [Authorize]
        public ActionResult Index(string sortOrder, string actionTypeFilter, string statusFilter, int? page)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.CurrentActionType = actionTypeFilter;
            ViewBag.CurrentStatus = statusFilter;

            var logs = db.AuditLogs.AsQueryable();

            // Filters
            if (!string.IsNullOrEmpty(actionTypeFilter) && actionTypeFilter != "All")
            {
                logs = logs.Where(l => l.ActionType == actionTypeFilter);
            }

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
            {
                logs = logs.Where(l => l.Status == statusFilter);
            }

            // Sort
            if (string.IsNullOrEmpty(sortOrder))
            {
                sortOrder = "date_desc"; // 👈 Default to descending order
            }

            switch (sortOrder)
            {
                case "date_desc":
                    logs = logs.OrderByDescending(l => l.CreatedAt);
                    break;
                default:
                    logs = logs.OrderBy(l => l.CreatedAt);
                    break;
            }


            ViewBag.ActionTypeList = new SelectList(db.AuditLogs.Select(l => l.ActionType).Distinct());
            ViewBag.StatusList = new SelectList(new[] { "All", "Success", "Failed" });

            // 👇 Pagination
            int pageSize = 10;
            int pageNumber = (page ?? 1);

            return View(logs.ToPagedList(pageNumber, pageSize));
        }









        // GET: AuditLogs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AuditLog auditLog = db.AuditLogs.Find(id);
            if (auditLog == null)
            {
                return HttpNotFound();
            }
            return View(auditLog);
        }

        // GET: AuditLogs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AuditLogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "AuditLogId,UserId,ActionType,AffectedTable,OldValue,NewValue,Status,CreatedAt")] AuditLog auditLog)
        {
            if (ModelState.IsValid)
            {
                db.AuditLogs.Add(auditLog);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(auditLog);
        }

        // GET: AuditLogs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AuditLog auditLog = db.AuditLogs.Find(id);
            if (auditLog == null)
            {
                return HttpNotFound();
            }
            return View(auditLog);
        }

        // POST: AuditLogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "AuditLogId,UserId,ActionType,AffectedTable,OldValue,NewValue,Status,CreatedAt")] AuditLog auditLog)
        {
            if (ModelState.IsValid)
            {
                db.Entry(auditLog).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(auditLog);
        }

        // GET: AuditLogs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AuditLog auditLog = db.AuditLogs.Find(id);
            if (auditLog == null)
            {
                return HttpNotFound();
            }
            return View(auditLog);
        }

        // POST: AuditLogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            AuditLog auditLog = db.AuditLogs.Find(id);
            db.AuditLogs.Remove(auditLog);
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
