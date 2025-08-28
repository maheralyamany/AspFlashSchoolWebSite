using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using FlashSchoolWebSite.Models;
using System.IO;
namespace FlashSchoolWebSite.Controllers
{
    public class SchoolNewsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        // GET: SchoolNews
        public ActionResult Index()
        {
            var schoolNews = db.SchoolNews.Include(s => s.StudyingYear);
            return View(schoolNews.ToList());
        }
        // GET: SchoolNews/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SchoolNews schoolNews = db.SchoolNews.Find(id);
            if (schoolNews == null)
            {
                return HttpNotFound();
            }
            return View(schoolNews);
        }
        // GET: SchoolNews/Create
        public ActionResult Create()
        {
            Session["CU_ST_YE"] = db.StudyingYear.Where(s => s.ISCurrentStudyingYear).SingleOrDefault().ID;
            ViewBag.StudyingYearID = new SelectList(db.StudyingYear, "ID", "StudyingYearName");
            return View();
        }
        // POST: SchoolNews/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SchoolNews schoolNews, HttpPostedFileBase upload)
        {
            if (Session["CU_ST_YE"] == null)
            {
                Session["CU_ST_YE"] = db.StudyingYear.Where(s => s.ISCurrentStudyingYear).SingleOrDefault().ID;
            }
            if (ModelState.IsValid)
            {
                if (upload != null)
                {
                    var datet = DateTime.Now;
                    var FileName = CheckTheSameName(upload.FileName);
                    string path = Path.Combine(Server.MapPath("~/Uploads"), FileName);
                    upload.SaveAs(path);
                    schoolNews.NewsLogo = FileName;
                    upload.SaveAs(path);
                    schoolNews.NewsLogo = FileName;
                    schoolNews.NewsDate = datet.Day.ToString() + "/" + datet.Month.ToString() + "/" + datet.Year.ToString();
                    schoolNews.StudyingYearID = int.Parse(Session["CU_ST_YE"].ToString());
                    db.SchoolNews.Add(schoolNews);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.NoImageFound = FlashSchoolWebSite.Views.SchoolNews.Resource.NoNewsImage;
                }
            }
            ViewBag.StudyingYearID = new SelectList(db.StudyingYear, "ID", "StudyingYearName", schoolNews.StudyingYearID);
            return View(schoolNews);
        }
        // GET: SchoolNews/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SchoolNews schoolNews = db.SchoolNews.Find(id);
            if (schoolNews == null)
            {
                return HttpNotFound();
            }
            ViewBag.StudyingYearID = new SelectList(db.StudyingYear, "ID", "StudyingYearName", schoolNews.StudyingYearID);
            return View(schoolNews);
        }
        // POST: SchoolNews/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SchoolNews schoolNews, HttpPostedFileBase upload)
        {
            if (ModelState.IsValid)
            {
                if (upload != null && !string.IsNullOrEmpty(upload.FileName))
                {
                    if (!string.IsNullOrEmpty(schoolNews.NewsLogo))
                    {
                        string oldpath = Path.Combine(Server.MapPath("~/Uploads"), schoolNews.NewsLogo);
                        System.IO.File.Delete(oldpath);
                    }
                    var FileName = CheckTheSameName(upload.FileName);
                    string path = Path.Combine(Server.MapPath("~/Uploads"), FileName);
                    upload.SaveAs(path);
                    schoolNews.NewsLogo = FileName;
                }
                db.Entry(schoolNews).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.StudyingYearID = new SelectList(db.StudyingYear, "ID", "StudyingYearName", schoolNews.StudyingYearID);
            return View(schoolNews);
        }
        private string CheckTheSameName(string fileName)
        {
            string newFilen = string.Empty;
            string path = string.Empty;
            while (true)
            {
                path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
                if (System.IO.File.Exists(path))
                {
                    newFilen = string.Empty;
                    string[] st = fileName.Split('.');
                    for (int i = 0; i < st.Length - 1; i++)
                    {
                        newFilen += st[i];
                    }
                    newFilen = newFilen + "_1." + st.Last();
                    fileName = newFilen;
                }
                else
                {
                    newFilen = fileName;
                    break;
                }
            }
            return newFilen;
        }
        // GET: SchoolNews/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SchoolNews schoolNews = db.SchoolNews.Find(id);
            if (schoolNews == null)
            {
                return HttpNotFound();
            }
            return View(schoolNews);
        }
        // POST: SchoolNews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SchoolNews schoolNews = db.SchoolNews.Find(id);
            if (schoolNews.NewsLogo != null)
            {
                string oldpath = Path.Combine(Server.MapPath("~/Uploads"), schoolNews.NewsLogo);
                System.IO.File.Delete(oldpath);
            }
            db.SchoolNews.Remove(schoolNews);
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
