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
    public class StudentsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private StudentInfoViewModel stuInfo;
        private StudentViewModel studentviewmodel;
        // GET: Students
        public ActionResult Index()
        {
            var students = db.Students.Include(s => s.Gender);
            return View(students.ToList());
        }

        // GET: Students/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            stuInfo = db.Select_student_info(student.ID);
            if (stuInfo == null)
            {
                stuInfo.ClassID = 0;
                stuInfo.SubClassID = 0;
                stuInfo.ParentID = 0;
                stuInfo.RelationTypeID = 0;
            }
            var parent = db.Parents.Where(s => s.ID == stuInfo.ParentID).SingleOrDefault();
            studentviewmodel = new StudentViewModel();
            studentviewmodel.Students.ID = student.ID;
            studentviewmodel.Students.StudentName = student.StudentName;
            studentviewmodel.Students.StudentPhone = student.StudentPhone;
            studentviewmodel.Students.GenderID = student.GenderID;

            studentviewmodel.Parents.ID = stuInfo.ParentID;
            studentviewmodel.Parents.ParentName = parent.ParentName;
            studentviewmodel.Parents.PaPhone = parent.PaPhone;
            ViewBag.RelationTypeName = db.RelationType.Where(s => s.ID == stuInfo.RelationTypeID).SingleOrDefault().RelationName;
            ViewBag.GenderName = db.Genders.Where(s => s.ID == student.GenderID).SingleOrDefault().GenderName;
            ViewBag.ClassName = db.Classes.Where(s => s.ID == stuInfo.ClassID).SingleOrDefault().ClassName;
            ViewBag.SubClassName = db.SubClasses.Where(s => s.ID == stuInfo.SubClassID).SingleOrDefault().SubClassName;
            return View(studentviewmodel);
        }

        // GET: Students/Create
        public ActionResult Create()
        {
            GetData();
            ViewBag.GenderID = new SelectList(db.Genders, "ID", "GenderName");
            return View();
        }

        private void GetData()
        {
            ViewBag.ClassID = new SelectList(db.Classes, "ID", "ClassName");
            ViewBag.SubClassID = new SelectList(db.SubClasses, "ID", "SubClassName");
            ViewBag.RelationID = new SelectList(db.RelationType, "ID", "RelationName");
            ViewBag.ParentID = new SelectList(db.Parents.OrderBy(s=>s.ParentName), "ID", "ParentName");
        }

        // POST: Students/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create( Student student,int ClassID,int SubClassID, Nullable<int> ParentID, int RelationID,string ParentPhone,string parentsName,string ParentFoundState)
        {
            if (ModelState.IsValidField("StudentName")&&( ModelState.IsValidField("parentsName")||(ParentFoundState != null && ParentFoundState == "true")))
            {
                long parentPh = 0;
                int parentId = 0;
                if (ParentFoundState!=null&& ParentFoundState=="true")
                {
                    parentId = ParentID??0;
                    parentPh = 0;
                }
                else
                {
                    parentId = 0;
                    if(ParentPhone!=null&& ParentPhone!="")
                        parentPh = long.Parse(ParentPhone);
                }
              int c=  db.Insert_student(student.StudentName, student.GenderID, student.StudentPhone, parentsName, RelationID, parentPh, ClassID, SubClassID, parentId);
                return RedirectToAction("Index");
            }

            GetData();
            ViewBag.GenderID = new SelectList(db.Genders, "ID", "GenderName", student.GenderID);
            return View(student);
        }

        // GET: Students/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }

            FillEditData(student);
            return View(studentviewmodel);
        }
        
        private void FillEditData(Student student)
        {
             stuInfo = db.Select_student_info(student.ID);
            if (stuInfo == null)
            {
                stuInfo.ClassID = 0;
                stuInfo.SubClassID = 0;
                stuInfo.ParentID = 0;
                stuInfo.RelationTypeID = 0;
            }
            var parent = db.Parents.Where(s => s.ID == stuInfo.ParentID).SingleOrDefault();
             studentviewmodel = new StudentViewModel();
            studentviewmodel.Students.ID = student.ID;
            studentviewmodel.Students.StudentName = student.StudentName;
            studentviewmodel.Students.StudentPhone = student.StudentPhone;
            studentviewmodel.Students.GenderID = student.GenderID;

            studentviewmodel.Parents.ID = stuInfo.ParentID;
            studentviewmodel.Parents.ParentName= parent.ParentName;
            studentviewmodel.Parents.PaPhone = parent.PaPhone;
           ViewBag.ClassID = new SelectList(db.Classes, "ID", "ClassName", stuInfo.ClassID);
            ViewBag.SubClassID = new SelectList(db.SubClasses, "ID", "SubClassName", stuInfo.SubClassID);
            ViewBag.RelationID = new SelectList(db.RelationType, "ID", "RelationName", stuInfo.RelationTypeID);
            ViewBag.ParentID = new SelectList(db.Parents.OrderBy(s => s.ParentName), "ID", "ParentName", stuInfo.ParentID);
            ViewBag.GenderID = new SelectList(db.Genders, "ID", "GenderName", student.GenderID);
        }

        // POST: Students/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(StudentViewModel studentView,int GenderID, int ClassID, int SubClassID, Nullable<int> ParentID, int RelationID, string ChooseType)
        {
            
            if (ModelState.IsValidField("StudentName") && ChooseType != null)
            {
               // ModelState.IsValidField("ParentName")
                string parentName = string.Empty;
                int parentId = 0;
                if (ChooseType == "ParentEdit")
                {
                    parentName = studentView.Parents.ParentName;
                    parentId = studentView.Parents.ID;
                }
                else if (ChooseType == "ParentNew")
                {
                    parentName = studentView.Parents.ParentName;
                    parentId = 0;

                }
                else if (ChooseType == "ParentExist")
                {
                    parentName = db.Parents.Where(s => s.ID == ParentID).SingleOrDefault().ParentName;
                    parentId = ParentID ?? 0;
                }

                
                db.Update_student(studentView.Students.ID, studentView.Students.StudentName, GenderID, studentView.Students.StudentPhone, parentName, RelationID, studentView.Parents.PaPhone, ClassID, SubClassID, parentId);
                return RedirectToAction("Index");
            }
            //    if (ModelState.IsValid)
            //{
            //    db.Entry(student).State = EntityState.Modified;
            //    db.SaveChanges();
            //    return RedirectToAction("Index");
            //}
            Student student = db.Students.Find(studentView.Students.ID);
            FillEditData(student);
            return View(studentviewmodel);
        }

        // GET: Students/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Student student = db.Students.Find(id);
            var parentID = db.StudentParent.Where(s => s.StudentID == student.ID).SingleOrDefault().ParentID;
            db.Students.Remove(student);
            db.SaveChanges();
            if (db.StudentParent.Where(s => s.ParentID == parentID).Count()==0)
            {
                Parent parent = db.Parents.Find(parentID);
                db.Parents.Remove(parent);
                db.SaveChanges();
            }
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
