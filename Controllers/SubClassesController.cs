using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using FlashSchoolWebSite.Models;

namespace FlashSchoolWebSite.Controllers
{
    public class SubClassesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: SubClasses
        public ActionResult Index()
        {
            return View(db.SubClasses.ToList());
        }

        // GET: SubClasses/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SubClass subClass = db.SubClasses.Find(id);
            if (subClass == null)
            {
                return HttpNotFound();
            }
            return View(subClass);
        }

        // GET: SubClasses/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SubClasses/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,SubClassName")] SubClass subClass)
        {
            if (ModelState.IsValid)
            {
                db.SubClasses.Add(subClass);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(subClass);
        }

        // GET: SubClasses/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SubClass subClass = db.SubClasses.Find(id);
            if (subClass == null)
            {
                return HttpNotFound();
            }
            return View(subClass);
        }

        // POST: SubClasses/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,SubClassName")] SubClass subClass)
        {
            if (ModelState.IsValid)
            {
                db.Entry(subClass).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(subClass);
        }

        // GET: SubClasses/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SubClass subClass = db.SubClasses.Find(id);
            if (subClass == null)
            {
                return HttpNotFound();
            }
            return View(subClass);
        }

        // POST: SubClasses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SubClass subClass = db.SubClasses.Find(id);
            db.SubClasses.Remove(subClass);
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
