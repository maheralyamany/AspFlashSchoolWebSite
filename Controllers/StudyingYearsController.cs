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
    public class StudyingYearsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: StudyingYears
        public ActionResult Index()
        {
            return View(db.StudyingYear.ToList().OrderByDescending(s=>s.ISCurrentStudyingYear));
        }

        // GET: StudyingYears/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            StudyingYear studyingYear = db.StudyingYear.Find(id);
            if (studyingYear == null)
            {
                return HttpNotFound();
            }
            return View(studyingYear);
        }

        // GET: StudyingYears/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: StudyingYears/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create( StudyingYear studyingYear)
        {
            if (ModelState.IsValid)
            {
                db.StudyingYear.Add(studyingYear);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(studyingYear);
        }

        // GET: StudyingYears/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            StudyingYear studyingYear = db.StudyingYear.Find(id);
            if (studyingYear == null)
            {
                return HttpNotFound();
            }
            return View(studyingYear);
        }

        // POST: StudyingYears/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit( StudyingYear studyingYear)
        {
            if (ModelState.IsValid)
            {
                db.Entry(studyingYear).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(studyingYear);
        }

        // GET: StudyingYears/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            StudyingYear studyingYear = db.StudyingYear.Find(id);
            if (studyingYear == null)
            {
                return HttpNotFound();
            }
            return View(studyingYear);
        }

        // POST: StudyingYears/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            StudyingYear studyingYear = db.StudyingYear.Find(id);
            db.StudyingYear.Remove(studyingYear);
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
