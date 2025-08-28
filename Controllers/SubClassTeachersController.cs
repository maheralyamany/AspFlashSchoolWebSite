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
    public class SubClassTeachersController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: SubClassTeachers
        public ActionResult Index()
        {
            var subClassTeachers = db.SubClassTeachers.Include(s => s.ClassSubClasses).Include(s => s.Cours).Include(s => s.Teacher).Include(s => s.Tearm).Where(s => s.ClassSubClasses.StudyingYear.ISCurrentStudyingYear);
            return View(subClassTeachers.ToList());
        }

        // GET: SubClassTeachers/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SubClassTeachers subClassTeachers = db.SubClassTeachers.Find(id);
            if (subClassTeachers == null)
            {
                return HttpNotFound();
            }
            return View(subClassTeachers);
        }

        // GET: SubClassTeachers/Create
        public ActionResult Create()
        {
            ViewBag.ClassSubClassesID = new SelectList(db.ClassSubClasses.Where(s=>s.StudyingYear.ISCurrentStudyingYear), "ID", "ID");
            ViewBag.CoursID = new SelectList(db.Courses, "ID", "CourseNameArabic");
            ViewBag.TeacherID = new SelectList(db.Teachers, "ID", "TeacherName");
            ViewBag.TearmID = new SelectList(db.Tearms, "ID", "TearmName");
            return View();
        }

        // POST: SubClassTeachers/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,ClassSubClassesID,TeacherID,CoursID,TearmID")] SubClassTeachers subClassTeachers)
        {
            if (ModelState.IsValid)
            {
                db.SubClassTeachers.Add(subClassTeachers);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.ClassSubClassesID = new SelectList(db.ClassSubClasses, "ID", "ID", subClassTeachers.ClassSubClassesID);
            ViewBag.CoursID = new SelectList(db.Courses, "ID", "CourseNameArabic", subClassTeachers.CoursID);
            ViewBag.TeacherID = new SelectList(db.Teachers, "ID", "TeacherName", subClassTeachers.TeacherID);
            ViewBag.TearmID = new SelectList(db.Tearms, "ID", "TearmName", subClassTeachers.TearmID);
            return View(subClassTeachers);
        }

        // GET: SubClassTeachers/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SubClassTeachers subClassTeachers = db.SubClassTeachers.Find(id);
            if (subClassTeachers == null)
            {
                return HttpNotFound();
            }
            ViewBag.ClassSubClassesID = new SelectList(db.ClassSubClasses, "ID", "ID", subClassTeachers.ClassSubClassesID);
            ViewBag.CoursID = new SelectList(db.Courses, "ID", "CourseNameArabic", subClassTeachers.CoursID);
            ViewBag.TeacherID = new SelectList(db.Teachers, "ID", "TeacherName", subClassTeachers.TeacherID);
            ViewBag.TearmID = new SelectList(db.Tearms, "ID", "TearmName", subClassTeachers.TearmID);
            return View(subClassTeachers);
        }

        // POST: SubClassTeachers/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,ClassSubClassesID,TeacherID,CoursID,TearmID")] SubClassTeachers subClassTeachers)
        {
            if (ModelState.IsValid)
            {
                db.Entry(subClassTeachers).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.ClassSubClassesID = new SelectList(db.ClassSubClasses, "ID", "ID", subClassTeachers.ClassSubClassesID);
            ViewBag.CoursID = new SelectList(db.Courses, "ID", "CourseNameArabic", subClassTeachers.CoursID);
            ViewBag.TeacherID = new SelectList(db.Teachers, "ID", "TeacherName", subClassTeachers.TeacherID);
            ViewBag.TearmID = new SelectList(db.Tearms, "ID", "TearmName", subClassTeachers.TearmID);
            return View(subClassTeachers);
        }

        // GET: SubClassTeachers/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SubClassTeachers subClassTeachers = db.SubClassTeachers.Find(id);
            if (subClassTeachers == null)
            {
                return HttpNotFound();
            }
            return View(subClassTeachers);
        }

        // POST: SubClassTeachers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SubClassTeachers subClassTeachers = db.SubClassTeachers.Find(id);
            db.SubClassTeachers.Remove(subClassTeachers);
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
