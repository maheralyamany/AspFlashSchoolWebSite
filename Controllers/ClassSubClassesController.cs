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
    public class ClassSubClassesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        // GET: ClassSubClasses
        public ActionResult Index()
        {
            var classSubClasses = db.ClassSubClasses.Include(c => c.Class).Include(c => c.StudyingYear).Include(c => c.SubClass);
            //classSubClasses = classSubClasses.OrderByDescending(s => s.StudyingYearID);
            classSubClasses = classSubClasses.Where(s => s.StudyingYear.ISCurrentStudyingYear);
            return View(classSubClasses.ToList());
        }
        // GET: ClassSubClasses/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ClassSubClasses classSubClasses = db.ClassSubClasses.Find(id);
            if (classSubClasses == null)
            {
                return HttpNotFound();
            }
            return View(classSubClasses);
        }
        // GET: ClassSubClasses/Create
        public ActionResult Create(int? id, int? clid, int? yid)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ClassSubClasses classSubClasses = db.ClassSubClasses.Find(id);
            if (classSubClasses == null)
            {
                return HttpNotFound();
            }
            var clSub = db.ClassSubClasses.Where(s => s.StudyingYearID == yid && s.ClassID == clid);
            ViewBag.ClassID = db.Classes.Where(s => s.ID == classSubClasses.ClassID).SingleOrDefault().ClassName;
            ViewBag.StudyingYearID = db.StudyingYear.Where(s => s.ISCurrentStudyingYear && s.ID == classSubClasses.StudyingYearID).SingleOrDefault().StudyingYearName;
            ViewBag.SubClassID = new SelectList(db.SubClasses.Where(s => clSub.Where(d => d.SubClassID == s.ID).Count() == 0), "ID", "SubClassName");
            return View(classSubClasses);
        }
        // POST: ClassSubClasses/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,SubClassID,ClassID,StudyingYearID")] ClassSubClasses classSubClasses)
        {
            if (ModelState.IsValid)
            {
                db.ClassSubClasses.Add(classSubClasses);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.ClassID = new SelectList(db.Classes, "ID", "ClassName", classSubClasses.ClassID);
            ViewBag.StudyingYearID = new SelectList(db.StudyingYear, "ID", "StudyingYearName", classSubClasses.StudyingYearID);
            ViewBag.SubClassID = new SelectList(db.SubClasses, "ID", "SubClassName", classSubClasses.SubClassID);
            return View(classSubClasses);
        }
        // GET: ClassSubClasses/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ClassSubClasses classSubClasses = db.ClassSubClasses.Find(id);
            if (classSubClasses == null)
            {
                return HttpNotFound();
            }
            var clSub = db.ClassSubClasses.Where(s => s.StudyingYearID == classSubClasses.StudyingYearID && s.ClassID == classSubClasses.ClassID);
            ViewBag.ClassID = db.Classes.Where(s => s.ID == classSubClasses.ClassID).SingleOrDefault().ClassName;
            ViewBag.StudyingYearID = db.StudyingYear.Where(s => s.ISCurrentStudyingYear && s.ID == classSubClasses.StudyingYearID).SingleOrDefault().StudyingYearName;
            ViewBag.SubClassID = new SelectList(db.SubClasses.Where(s => clSub.Where(d => d.SubClassID == s.ID).Count() == 0 || s.ID == classSubClasses.SubClassID), "ID", "SubClassName", classSubClasses.SubClassID);
            return View(classSubClasses);
        }
        // POST: ClassSubClasses/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,SubClassID,ClassID,StudyingYearID")] ClassSubClasses classSubClasses)
        {
            if (ModelState.IsValid)
            {
                db.Entry(classSubClasses).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.ClassID = new SelectList(db.Classes, "ID", "ClassName", classSubClasses.ClassID);
            ViewBag.StudyingYearID = new SelectList(db.StudyingYear, "ID", "StudyingYearName", classSubClasses.StudyingYearID);
            ViewBag.SubClassID = new SelectList(db.SubClasses, "ID", "SubClassName", classSubClasses.SubClassID);
            return View(classSubClasses);
        }
        // GET: ClassSubClasses/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ClassSubClasses classSubClasses = db.ClassSubClasses.Find(id);
            if (classSubClasses == null)
            {
                return HttpNotFound();
            }
            return View(classSubClasses);
        }
        // POST: ClassSubClasses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            ClassSubClasses classSubClasses = db.ClassSubClasses.Find(id);
            db.ClassSubClasses.Remove(classSubClasses);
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
