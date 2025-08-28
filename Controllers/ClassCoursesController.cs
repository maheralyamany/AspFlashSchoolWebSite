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
    public class ClassCoursesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: ClassCourses
        public ActionResult Index()
        {

            var classCourse = from app in db.ClassCourse
                              join cours in db.Courses
                       on app.CoursID equals cours.ID
                              join clas in db.Classes
                              on app.ClassID equals clas.ID

                              select new ClassCourseViewModel
                              {
                                  ID=app.ID,
                                  ClassID=app.ClassID,
                                  CourseName = cours.CourseNameArabic,
                                  ClassName=clas.ClassName
                              };

            classCourse = classCourse.OrderBy(s => s.ClassID);
            return View(classCourse.ToList());
        }

        // GET: ClassCourses/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ClassCourse classCourse = db.ClassCourse.Find(id);
            if (classCourse == null)
            {
                return HttpNotFound();
            }
            return View(classCourse);
        }

        // GET: ClassCourses/Create
        public ActionResult Create(int? id)
        {
            var cl = db.ClassCourse.Where(s=>s.ClassID==id);
            ViewBag.CourseID = new SelectList(db.Courses.Where(s=>cl.Where(d=>d.CoursID==s.ID).Count()==0), "ID", "CourseNameArabic");
            //ViewBag.CourseID = new SelectList(db.Courses, "ID", "CourseNameArabic");
            ViewBag.ClassID = new SelectList(db.Classes.Where(s=>s.ID==id), "ID", "ClassName");
            return View();
        }

        // POST: ClassCourses/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,CourseID,ClassID")] ClassCourse classCourse)
        {
            if (ModelState.IsValid)
            {
                db.ClassCourse.Add(classCourse);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CourseID = new SelectList(db.Courses, "ID", "CourseNameArabic");
            ViewBag.ClassID = new SelectList(db.Classes, "ID", "ClassName", classCourse.ClassID);
            return View(classCourse);
        }

        // GET: ClassCourses/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ClassCourse classCourse = db.ClassCourse.Find(id);
            if (classCourse == null)
            {
                return HttpNotFound();
            }
            var cl = db.ClassCourse.Where(s => s.ClassID == classCourse.ClassID);
            var ID= db.Courses.Where(s => s.ID == classCourse.CoursID).SingleOrDefault().ID;
            ViewBag.CourseID = new SelectList(db.Courses.Where(s => cl.Where(d => d.CoursID == s.ID).Count() == 0||s.ID==ID), "ID", "CourseNameArabic",ID);
            ViewBag.ClassID = new SelectList(db.Classes.Where(s=>s.ID== classCourse.ClassID), "ID", "ClassName", classCourse.ClassID);
            return View(classCourse);
        }

        // POST: ClassCourses/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,CourseID,ClassID")] ClassCourse classCourse)
        {
            if (ModelState.IsValid)
            {
                db.Entry(classCourse).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CourseID = new SelectList(db.Courses, "ID", "CourseNameArabic");
            ViewBag.ClassID = new SelectList(db.Classes, "ID", "ClassName", classCourse.ClassID);
            return View(classCourse);
        }

        // GET: ClassCourses/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ClassCourse classCourse = db.ClassCourse.Find(id);
            if (classCourse == null)
            {
                return HttpNotFound();
            }
            return View(classCourse);
        }

        // POST: ClassCourses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            ClassCourse classCourse = db.ClassCourse.Find(id);
            db.ClassCourse.Remove(classCourse);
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
