using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace FlashSchoolWebSite.Models
{
    public class AbsenceMonth
    {
        [Key]
        public int ID { get; set; }
        public int SubClassTeachersID { get; set; }
        public int MonthID { get; set; }
        public virtual SubClassTeachers SubClassTeachers { get; set; }
    }
    public class AbsenceType
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string AbsenceTypeName { get; set; }
        public string AbsenceTypeMessage { get; set; }
        public virtual ICollection<StudentsAbsence> StudentsAbsence { get; set; }
    }
    public class AdminTeacherNotification
    {
        [Key]
        public int ID { get; set; }
        public int NotificationID { get; set; }
        public int TeacherID { get; set; }
        public virtual Notification Notification { get; set; }
        public virtual Teacher Teacher { get; set; }
    }
    public class Class
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [Display(Name = "className", ResourceType = typeof(FlashSchoolWebSite.Views.Classes.Resource))]
        public string ClassName { get; set; }
        [Display(Name = "stuCount", ResourceType = typeof(FlashSchoolWebSite.Views.Classes.Resource))]
        public int SubClassesCount { get; set; }
        public virtual ICollection<ClassCourse> ClassCourse { get; set; }
        public virtual ICollection<ClassSubClasses> ClassSubClasses { get; set; }
    }
    public class ClassCourse
    {
        [Key]
        public int ID { get; set; }
        public int ClassID { get; set; }
        public int CoursID { get; set; }
        public virtual Class Class { get; set; }
        public virtual Cours Cours { get; set; }
        //public virtual ICollection<ClassCourseTearm> ClassCourseTearm { get; set; }
    }
    //public class ClassCourseTearm
    //{
    //    [Key]
    //    public int ID { get; set; }
    //    public int ClassCourseID { get; set; }
    //    public int StudyingYearTearmsID { get; set; }
    //    public virtual ClassCourse ClassCourse { get; set; }
    //    public virtual StudyingYearTearms StudyingYearTearms { get; set; }
    //    public virtual ICollection<StudentsAbsence> StudentsAbsence { get; set; }
    //}
    public class ClassSubClasses
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [Display(Name = "SubClassName", ResourceType = typeof(FlashSchoolWebSite.Views.SubClasses.Re))]
        public int SubClassID { get; set; }
        [Required]
        [Display(Name = "className", ResourceType = typeof(FlashSchoolWebSite.Views.Classes.Resource))]
        public int ClassID { get; set; }
        [Required]
        [Display(Name = "StudyingYear", ResourceType = typeof(FlashSchoolWebSite.Views.StudyingYears.Resource))]
        public int StudyingYearID { get; set; }
        public virtual SubClass SubClass { get; set; }
        public virtual Class Class { get; set; }
        public virtual StudyingYear StudyingYear { get; set; }
        public virtual ICollection<StudentInfo> StudentInfo { get; set; }
        public virtual ICollection<SubClassTeachers> SubClassTeachers { get; set; }
    }
    public class Cours
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [Display(Name = "CourseNameAr", ResourceType = typeof(FlashSchoolWebSite.Views.Cours.Resource))]
        public string CourseNameArabic { get; set; }
        [Required]
        [Display(Name = "CourseNameEn", ResourceType = typeof(FlashSchoolWebSite.Views.Cours.Resource))]
        public string CourseNameEnglish { get; set; }
        public virtual ICollection<ClassCourse> ClassCourse { get; set; }
        public virtual ICollection<SubClassTeachers> SubClassTeachers { get; set; }
    }
    public class Day
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string DayNameArabic { get; set; }
        [Required]
        public string DayNameEnglish { get; set; }
        public virtual ICollection<DayLessons> DayLessons { get; set; }
        public virtual ICollection<StudentsAbsence> StudentsAbsence { get; set; }
    }
    public class DayLessons
    {
        [Key]
        public int ID { get; set; }
        public int SubClassTeachersID { get; set; }
        public int DayID { get; set; }
        public int LessonID { get; set; }
        public virtual SubClassTeachers SubClassTeachers { get; set; }
        public virtual Day Day { get; set; }
        public virtual Lesson Lesson { get; set; }
    }
    public class DegreeClass
    {
        [Key]
        public int ID { get; set; }
        public int DegreesClassifyID { get; set; }
        //public int SubClassTeachersID { get; set; }
        public virtual DegreesClassify DegreesClassify { get; set; }
        //public virtual SubClassTeachers SubClassTeachers { get; set; }
        public virtual ICollection<EffortDegrees> EffortDegrees { get; set; }
    }
    public class DegreesClassify
    {
        [Key]
        public int ID { get; set; }
        public int HomeWorkDegree { get; set; }
        public int PresentDegree { get; set; }
        public int PaperExamDegree { get; set; }
        public int OralExamDegree { get; set; }
        public string Description { get; set; }
        [Required]
        public int TeacherID { get; set; }
        [Required]
        public int MonthID { get; set; }
        public virtual Teacher Teacher { get; set; }
        public virtual Month Month { get; set; }
        public virtual ICollection<DegreeClass> DegreeClass { get; set; }
    }
    public class EffortDegrees
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public double HomeWorkDegree { get; set; }
        [Required]
        public double PresentDegree { get; set; }
        [Required]
        public double PaperExamDegree { get; set; }
        [Required]
        public double OralExamDegree { get; set; }
        [Required]
        public int StudentID { get; set; }
        [Required]
        public int DegreeClassID { get; set; }
        public virtual Student Student { get; set; }
        public virtual DegreeClass DegreeClass { get; set; }
    }
    public class GenaralNotifications
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string NotificationTitle { get; set; }
        [Required]
        public string NotificationContent { get; set; }
        [Required]
        public DateTime SendingDate { get; set; }
        public DateTime ExpDate { get; set; }
        [Required]
        public int RoleID { get; set; }
        public virtual IdentityRole Role { get; set; }
    }
    public class Gender
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string GenderName { get; set; }
        public virtual ICollection<Student> Students { get; set; }
    }
    public class Lesson
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string LessonName { get; set; }
        //public TimeSpan LessonStart { get; set; }
        //public TimeSpan LessonEnd { get; set; }
        public virtual ICollection<DayLessons> DayLessons { get; set; }
    }
    public class Month
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string MonthName { get; set; }
        public int MonthNameNumber { get; set; }
        public virtual ICollection<DegreesClassify> DegreesClassify { get; set; }
        public virtual ICollection<MonthsMarks> MonthsMarks { get; set; }
    }
    public class MonthsMarks
    {
        [Key]
        public int ID { get; set; }
        public double TotalMonthMark { get; set; }
        public int StudentID { get; set; }
        public int SubClassTeachersID { get; set; }
        public int MonthID { get; set; }
        public virtual Student Student { get; set; }
        public virtual SubClassTeachers SubClassTeachers { get; set; }
        public virtual Month Month { get; set; }
    }
    public class NoticeIllegal
    {
        [Key]
        public int ID { get; set; }
        public DateTime NoticeDate { get; set; }
        [Required]
        public string NoticeType { get; set; }
        [Required]
        public string Note { get; set; }
        [Required]
        public int StudentID { get; set; }
        public virtual Student Student { get; set; }
    }
    public class Notification
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string Notification1 { get; set; }
        public DateTime SendingDate { get; set; }
        public int IsShowed { get; set; }
        [Required]
        public int NotificationsTypesID { get; set; }
        public virtual NotificationsTypes NotificationsTypes { get; set; }
        public virtual ICollection<AdminTeacherNotification> AdminTeacherNotification { get; set; }
        public virtual ICollection<StudentsAbsence> StudentsAbsence { get; set; }
        public virtual ICollection<TeacherParentNotification> TeacherParentNotification { get; set; }
        public virtual ICollection<TeacherStudentNotification> TeacherStudentNotification { get; set; }
    }
    public class NotificationsTypes
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string NotificationType { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; }
    }
    public class Parent
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [Display(Name = "parentName", ResourceType = typeof(FlashSchoolWebSite.Views.Students.Res))]
        public string ParentName { get; set; }
        [Display(Name = "ParentPhone", ResourceType = typeof(FlashSchoolWebSite.Views.Students.Res))]
        public long PaPhone { get; set; }
        public virtual ICollection<StudentParent> StudentParent { get; set; }
        public virtual ICollection<TeacherParentNotification> TeacherParentNotification { get; set; }
    }
    public class RelationType
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string RelationName { get; set; }
        public virtual ICollection<StudentParent> StudentParent { get; set; }
    }
    public class SStudyingStateChange
    {
        [Key]
        public int ID { get; set; }
        public bool StudyingState { get; set; }
        public System.DateTime UpdeteDate { get; set; }
        public int StudentID { get; set; }
        public virtual Student Student { get; set; }
    }
    public class SchoolInfo
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string SchoolName { get; set; }
        public int SchoolPhone { get; set; }
        public string SchoolLogo { get; set; }
        public string SchoolAddress { get; set; }
    }
    public class SchoolNews
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [Display(Name = "NewsTitle", ResourceType = typeof(FlashSchoolWebSite.Views.SchoolNews.Resource))]
        public string NewsTitle { get; set; }
        [AllowHtml]
        [Required]
        [Display(Name = "NewsSubject", ResourceType = typeof(FlashSchoolWebSite.Views.SchoolNews.Resource))]
        public string NewsSubject { get; set; }
        [Display(Name = "NewsLogo", ResourceType = typeof(FlashSchoolWebSite.Views.SchoolNews.Resource))]
        public string NewsLogo { get; set; }
        [Display(Name = "NewsDate", ResourceType = typeof(FlashSchoolWebSite.Views.SchoolNews.Resource))]
        public string NewsDate { get; set; }
        [Display(Name = "StudyingYear", ResourceType = typeof(FlashSchoolWebSite.Views.SchoolNews.Resource))]
        public int StudyingYearID { get; set; }
        public virtual StudyingYear StudyingYear { get; set; }
    }
    //public class SchoolUsers
    //{
    //    [Key]
    //    public int ID { get; set; }
    //    public string UserName { get; set; }
    //    public string UserPassword { get; set; }
    //    public int QueID { get; set; }
    //    public string QueAnswer { get; set; }
    //    public int UserGroupID { get; set; }
    //    public int UserUserID { get; set; }
    //    public bool IsFirstLogin { get; set; }
    //}
    public class Student
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [Display(Name = "StudentName", ResourceType = typeof(FlashSchoolWebSite.Views.Students.Res))]
        public string StudentName { get; set; }
        [Required]
        [Display(Name = "Gender", ResourceType = typeof(FlashSchoolWebSite.Views.Students.Res))]
        public int GenderID { get; set; }
        [Display(Name = "StudentPhone", ResourceType = typeof(FlashSchoolWebSite.Views.Students.Res))]
        public long StudentPhone { get; set; }
        public virtual Gender Gender { get; set; }
        public virtual ICollection<EffortDegrees> EffortDegrees { get; set; }
        public virtual ICollection<MonthsMarks> MonthsMarks { get; set; }
        public virtual ICollection<NoticeIllegal> NoticeIllegal { get; set; }
        public virtual ICollection<SStudyingStateChange> SStudyingStateChange { get; set; }
        public virtual ICollection<StudentInfo> StudentInfo { get; set; }
        public virtual ICollection<StudentParent> StudentParent { get; set; }
        public virtual ICollection<StudentResultBlock> StudentResultBlock { get; set; }
        public virtual ICollection<StudentsAbsence> StudentsAbsence { get; set; }
        public virtual ICollection<TeacherStudentNotification> TeacherStudentNotification { get; set; }
        public virtual ICollection<TearmDegrees> TearmDegrees { get; set; }
    }
    public class StudentInfo
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int StudentID { get; set; }
        [Required]
        public int ClassSubClassesID { get; set; }
        public virtual Student Student { get; set; }
        public virtual ClassSubClasses ClassSubClasses { get; set; }
    }
    public class StudentParent
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int StudentID { get; set; }
        [Required]
        public int ParentID { get; set; }
        [Required]
        public int RelationTypeID { get; set; }
        public virtual Student Student { get; set; }
        public virtual Parent Parent { get; set; }
        public virtual RelationType RelationType { get; set; }
    }
    public class StudentResultBlock
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public bool IsBlocked { get; set; }
        [Required]
        public int StudentID { get; set; }
        public virtual Student Student { get; set; }
    }
    public class StudentsAbsence
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public DateTime StudentAbsenceDate { get; set; }
        [Required]
        public int StudentID { get; set; }
        [Required]
        public int AbsenceTypeID { get; set; }
        [Required]
        public int DayID { get; set; }
        public int SubClassTeachersID { get; set; }
        public int NotificationID { get; set; }
        public virtual Student Student { get; set; }
        public virtual AbsenceType AbsenceType { get; set; }
        public virtual Day Day { get; set; }
        public virtual SubClassTeachers SubClassTeachers { get; set; }
        public virtual Notification Notification { get; set; }
    }
    public class StudyingYear
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [Display(Name = "StudyingYear", ResourceType = typeof(FlashSchoolWebSite.Views.StudyingYears.Resource))]
        public string StudyingYearName { get; set; }
        [Display(Name = "yearState", ResourceType = typeof(FlashSchoolWebSite.Views.StudyingYears.Resource))]
        public bool ISCurrentStudyingYear { get; set; }
        public virtual ICollection<ClassSubClasses> ClassSubClasses { get; set; }
        public virtual ICollection<SchoolNews> SchoolNews { get; set; }
        //public virtual ICollection<StudyingYearTearms> StudyingYearTearms { get; set; }
    }
    //public class StudyingYearTearms
    //{
    //    [Key]
    //    public int ID { get; set; }
    //    //[Required]
    //    //public int StudyingYearID { get; set; }
    //    [Required]
    //    public int TearmID { get; set; }
    //   // public virtual StudyingYear StudyingYear { get; set; }
    //    public virtual Tearm Tearm { get; set; }
    //    //public virtual ICollection<ClassCourseTearm> ClassCourseTearm { get; set; }
    //    public virtual ICollection<SubClassTeachers> SubClassTeachers { get; set; }
    //}
    public class SubClass
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [Display(Name = "SubClassName", ResourceType = typeof(FlashSchoolWebSite.Views.SubClasses.Re))]
        public string SubClassName { get; set; }
        public virtual ICollection<ClassSubClasses> ClassSubClasses { get; set; }
    }
    public class SubClassTeachers
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int ClassSubClassesID { get; set; }
        [Required]
        public int TeacherID { get; set; }
        [Required]
        public int CoursID { get; set; }
       
        public int TearmID { get; set; }
        public virtual ClassSubClasses ClassSubClasses { get; set; }
        public virtual Teacher Teacher { get; set; }
        public virtual Cours Cours { get; set; }
        public virtual Tearm Tearm { get; set; }
        public virtual ICollection<AbsenceMonth> AbsenceMonth { get; set; }
        public virtual ICollection<DayLessons> DayLessons { get; set; }
        //public virtual ICollection<DegreeClass> DegreeClass { get; set; }
        public virtual ICollection<MonthsMarks> MonthsMarks { get; set; }
        public virtual ICollection<TearmDegreesBlock> TearmDegreesBlock { get; set; }
        public virtual ICollection<StudentsAbsence> StudentsAbsence { get; set; }
    }
    public class Teacher
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [Display(Name = "EmpNo", ResourceType = typeof(FlashSchoolWebSite.Views.Teachers.Re))]
        public long EmpNo { get; set; }
        [Required]
        [Display(Name = "EmpName", ResourceType = typeof(FlashSchoolWebSite.Views.Teachers.Re))]
        public string TeacherName { get; set; }
        [Required]
        [Display(Name = "EmpSpic", ResourceType = typeof(FlashSchoolWebSite.Views.Teachers.Re))]
        public string TeacherSpicialize { get; set; }
        [Display(Name = "EmpPhone", ResourceType = typeof(FlashSchoolWebSite.Views.Teachers.Re))]
        public long TeacherPhone { get; set; }
        [MaxLength(150)]
        [Display(Name = "EmpJop", ResourceType = typeof(FlashSchoolWebSite.Views.Teachers.Re))]
        public string Job { get; set; }
        public virtual ICollection<DegreesClassify> DegreesClassify { get; set; }
        public virtual ICollection<SubClassTeachers> SubClassTeachers { get; set; }
        public virtual ICollection<AdminTeacherNotification> AdminTeacherNotification { get; set; }
        //public virtual IdentityUserRole Role { get; set; }
    }
    public class TeacherParentNotification
    {
        [Key]
        public int ID { get; set; }
        public int SendID { get; set; }
        public int ParentID { get; set; }
        public int NotificationID { get; set; }
        public virtual Parent Parent { get; set; }
        public virtual Notification Notification { get; set; }
    }
    public class TeacherStudentNotification
    {
        [Key]
        public int ID { get; set; }
        public int SendID { get; set; }
        public int StudentID { get; set; }
        public int NotificationID { get; set; }
        public virtual Student Student { get; set; }
        public virtual Notification Notification { get; set; }
    }
    public class Tearm
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string TearmName { get; set; }
        public virtual ICollection<SubClassTeachers> SubClassTeachers { get; set; }
    }
    public class TearmDegrees
    {
        [Key]
        public int ID { get; set; }
        public double Degree { get; set; }
        public double Monthresultant { get; set; }
        [Required]
        public int StudentID { get; set; }
        public int TearmDegreesBlockID { get; set; }
        public virtual Student Student { get; set; }
        public virtual TearmDegreesBlock TearmDegreesBlock { get; set; }
    }
    public class TearmDegreesBlock
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public bool ResultBlockState { get; set; }
        [Required]
        public int SubClassTeachersID { get; set; }

        public virtual SubClassTeachers SubClassTeachers { get; set; }
        public virtual ICollection<TearmDegrees> TearmDegrees { get; set; }
    }


}