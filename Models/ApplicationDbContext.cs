using System;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;

using Microsoft.AspNet.Identity.EntityFramework;

namespace FlashSchoolWebSite.Models {
	public class ApplicationDbContext : IdentityDbContext<ApplicationUser> {
		public ApplicationDbContext()
			: base("Server=localhost;DataBase=SchoolWebSite;Integrated Security=True", throwIfV1Schema: false) {
		}

		public static ApplicationDbContext Create() {
			return new ApplicationDbContext();
		}
		public virtual DbSet<AbsenceMonth> AbsenceMonth { get; set; }
		public virtual DbSet<AbsenceType> AbsenceType { get; set; }
		public virtual DbSet<ClassCourse> ClassCourse { get; set; }
		//public virtual DbSet<ClassCourseTearm> ClassCourseTearm { get; set; }
		public virtual DbSet<ClassSubClasses> ClassSubClasses { get; set; }
		public virtual DbSet<Class> Classes { get; set; }
		public virtual DbSet<Cours> Courses { get; set; }
		public virtual DbSet<DayLessons> DayLessons { get; set; }
		public virtual DbSet<Day> Days { get; set; }
		public virtual DbSet<DegreeClass> DegreeClass { get; set; }
		public virtual DbSet<DegreesClassify> DegreesClassify { get; set; }
		public virtual DbSet<EffortDegrees> EffortDegrees { get; set; }
		public virtual DbSet<GenaralNotifications> GenaralNotifications { get; set; }
		public virtual DbSet<Gender> Genders { get; set; }
		public virtual DbSet<Lesson> Lessons { get; set; }
		public virtual DbSet<Month> Months { get; set; }
		public virtual DbSet<MonthsMarks> MonthsMarks { get; set; }
		public virtual DbSet<NoticeIllegal> NoticeIllegal { get; set; }
		public virtual DbSet<Notification> Notifications { get; set; }
		public virtual DbSet<NotificationsTypes> NotificationsTypes { get; set; }
		public virtual DbSet<Parent> Parents { get; set; }
		public virtual DbSet<RelationType> RelationType { get; set; }
		public virtual DbSet<SStudyingStateChange> SStudyingStateChange { get; set; }
		public virtual DbSet<SchoolNews> SchoolNews { get; set; }
		public virtual DbSet<StudentInfo> StudentInfo { get; set; }
		public virtual DbSet<StudentParent> StudentParent { get; set; }
		public virtual DbSet<Student> Students { get; set; }
		public virtual DbSet<StudentsAbsence> StudentsAbsence { get; set; }
		public virtual DbSet<StudyingYear> StudyingYear { get; set; }
		//public virtual DbSet<StudyingYearTearms> StudyingYearTearms { get; set; }
		public virtual DbSet<SubClassTeachers> SubClassTeachers { get; set; }
		public virtual DbSet<SubClass> SubClasses { get; set; }
		public virtual DbSet<TeacherParentNotification> TeacherParentNotification { get; set; }
		public virtual DbSet<TeacherStudentNotification> TeacherStudentNotification { get; set; }
		public virtual DbSet<Teacher> Teachers { get; set; }
		public virtual DbSet<TearmDegrees> TearmDegrees { get; set; }
		public virtual DbSet<TearmDegreesBlock> TearmDegreesBlock { get; set; }
		public virtual DbSet<Tearm> Tearms { get; set; }
		public virtual DbSet<AdminTeacherNotification> AdminTeacherNotification { get; set; }
		public virtual DbSet<SchoolInfo> SchoolInfo { get; set; }
		public virtual DbSet<StudentResultBlock> StudentResultBlock { get; set; }
		public virtual int Insert_student(string student_Name, Nullable<int> gender_ID, Nullable<long> student_Phone, string parent_Name, Nullable<int> relation_ID, Nullable<long> pa_Phone, Nullable<int> class_ID, Nullable<int> subClass_ID, Nullable<int> parent_ID) {
			int val = 0;

			using (SqlConnection connect = new SqlConnection(this.Database.Connection.ConnectionString)) {
				try {
					using (SqlCommand cmd = new SqlCommand("insert_student", connect)) {
						cmd.CommandType = CommandType.StoredProcedure;
						cmd.Parameters.AddWithValue("Student_Name", student_Name);
						cmd.Parameters.AddWithValue("Gender_ID", gender_ID);
						cmd.Parameters.AddWithValue("Student_Phone", student_Phone);
						cmd.Parameters.AddWithValue("Parent_Name", parent_Name);
						cmd.Parameters.AddWithValue("Relation_ID", relation_ID);
						cmd.Parameters.AddWithValue("Pa_Phone", pa_Phone);
						cmd.Parameters.AddWithValue("Class_ID", class_ID);
						cmd.Parameters.AddWithValue("SubClass_ID", subClass_ID);
						cmd.Parameters.AddWithValue("Parent_ID", parent_ID);
						connect.Open();
						val = cmd.ExecuteNonQuery();
						connect.Close();
					}
				} catch (Exception) {
					connect.Close();
				}
			}
			return val;
		}

		public virtual int Update_student(int Students_ID, string Student_Name, Nullable<int> Gender_ID, Nullable<long> Student_Phone, string Parent_Name, Nullable<int> Relation_ID, Nullable<long> Pa_Phone, Nullable<int> Class_ID, Nullable<int> SubClass_ID, Nullable<int> Parent_ID) {
			int val = 0;

			using (SqlConnection connect = new SqlConnection(this.Database.Connection.ConnectionString)) {
				try {
					using (SqlCommand cmd = new SqlCommand("update_student", connect)) {
						cmd.CommandType = CommandType.StoredProcedure;
						cmd.Parameters.AddWithValue("Students_ID", Students_ID);
						cmd.Parameters.AddWithValue("Student_Name", Student_Name);
						cmd.Parameters.AddWithValue("Gender_ID", Gender_ID);
						cmd.Parameters.AddWithValue("Student_Phone", Student_Phone);
						cmd.Parameters.AddWithValue("Parent_Name", Parent_Name);
						cmd.Parameters.AddWithValue("Relation_ID", Relation_ID);
						cmd.Parameters.AddWithValue("Pa_Phone", Pa_Phone);
						cmd.Parameters.AddWithValue("Class_ID", Class_ID);
						cmd.Parameters.AddWithValue("SubClass_ID", SubClass_ID);
						cmd.Parameters.AddWithValue("Parent_ID", Parent_ID);
						connect.Open();
						val = cmd.ExecuteNonQuery();
						connect.Close();
					}
				} catch (Exception) {
					connect.Close();
				}
			}
			return val;
		}
		public virtual StudentInfoViewModel Select_student_info(int ID) {
			StudentInfoViewModel stu = null;

			using (SqlConnection connect = new SqlConnection(this.Database.Connection.ConnectionString)) {
				try {
					using (SqlCommand cmd = new SqlCommand("select_student_info", connect)) {
						cmd.CommandType = CommandType.StoredProcedure;
						cmd.Parameters.AddWithValue("ID", ID);
						connect.Open();
						using (SqlDataReader dr = cmd.ExecuteReader()) {
							while (dr.Read()) {
								stu = new StudentInfoViewModel();
								stu.ClassID = dr.GetInt32(0);
								stu.SubClassID = dr.GetInt32(1);
								stu.ParentID = dr.GetInt32(2);
								stu.RelationTypeID = dr.GetInt32(3);
							}
							dr.Close();
							connect.Close();
						}
					}
				} catch (Exception) {
					connect.Close();
				}
			}
			return stu;
		}
	}
}
