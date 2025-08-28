namespace FlashSchoolWebSite.Models {
	public class DBQuerys {
		public static string studying_year_Inserted_Trigger =>
			"    CREATE TRIGGER studying_year_Inserted " +
			"ON StudyingYears AFTER INSERT" +
			" AS BEGIN " +
			"declare @studying_year_id int=(select ID from inserted) " +
			"INSERT INTO StudyingYearTearms (StudyingYear_ID,TearmID) VALUES(@studying_year_id ,1) " +
			"INSERT INTO StudyingYearTearms (StudyingYear_ID,TearmID) VALUES(@studying_year_id,2) END";

		public static string insert_student_Proc => "    CREATE PROCEDURE insert_student" +
			" @Student_Name nvarchar(150),@Gender_ID int,@Student_Phone varchar(15),@Parent_Name nvarchar(150), @Relation_ID int,@Pa_Phone varchar(15) ,@Class_ID int  ,@SubClass_ID int,@Parent_ID int " +
			"AS " +
			"DECLARE @student_id int, @parents_id int, @year_id int , @class_subclass_id int" +
			" set @year_id=(SELECT ISNULL(ID,0) FROM dbo.StudyingYears WHERE (ISCurrentStudyingYear = 1))" +
			" set @class_subclass_id = (SELECT ISNULL(ID,0) FROM ClassSubClasses WHERE ClassSubClasses.ClassID=@Class_ID AND dbo.ClassSubClasses.SubClassID= @SubClass_ID AND dbo.ClassSubClasses.StudyingYearID= @year_id) " +
			"if(ISNULL(@class_subclass_id,0)=0) " +
			"set @class_subclass_id = 0" +
			" IF(@class_subclass_id= 0)" +
			" BEGIN " +
			"INSERT INTO ClassSubClasses(SubClassID, ClassID, StudyingYearID) VALUES(@SubClass_ID, @Class_ID, @year_id) set @class_subclass_id = SCOPE_IDENTITY() " +
			"END" +
			" BEGIN" +
			" INSERT INTO Students(StudentName, GenderID, StudentPhone) values(@Student_Name, @Gender_ID, @Student_Phone) " +
			"set @student_id = SCOPE_IDENTITY()" +
			" if(@Parent_ID=0) " +
			"BEGIN " +
			"INSERT INTO Parents(ParentName, PaPhone) VALUES(@Parent_Name, @Pa_Phone) " +
			"set @parents_id = SCOPE_IDENTITY() " +
			"INSERT INTO StudentParents(ParentID, StudentID, RelationTypeID) VALUES(@parents_id, @student_id, @Relation_ID) END " +
			"else " +
			"BEGIN " +
			"INSERT INTO StudentParents(ParentID, StudentID, RelationTypeID) VALUES(@Parent_ID, @student_id, @Relation_ID) END" +
			" INSERT INTO StudentInfoes(ClassSubClassesID, StudentID) VALUES(@class_subclass_id, @student_id) " +
			"END";

		public static string select_student_info_Proc => "CREATE PROCEDURE select_student_info @ID int AS BEGIN SELECT ClassSubClasses.ClassID, ClassSubClasses.SubClassID, StudentParents.ParentID, StudentParents.RelationTypeID FROM ClassSubClasses INNER JOIN StudentInfoes ON ClassSubClasses.ID = StudentInfoes.ClassSubClassesID INNER JOIN Students ON StudentInfoes.StudentID = Students.ID INNER JOIN StudentParents ON Students.ID = StudentParents.StudentID INNER JOIN StudyingYears ON ClassSubClasses.StudyingYearID = StudyingYears.ID WHERE (StudyingYears.ISCurrentStudyingYear = 1) AND (Students.ID = @ID) END";

		public static string update_student_Proc => "CREATE PROCEDURE update_student @Students_ID int, @Student_Name nvarchar(250), @Gender_ID int, @Student_Phone bigint, @Parent_Name nvarchar(250), @Relation_ID int, @Pa_Phone bigint, @Class_ID int  , @SubClass_ID int , @Parent_ID int AS declare @year_id int , @class_subclass_id int,@pa_ID int set @year_id=(SELECT ISNULL(ID,0) FROM StudyingYears WHERE (ISCurrentStudyingYear = 1)) set @class_subclass_id = (SELECT ISNULL(ID,0) FROM ClassSubClasses WHERE ClassSubClasses.ClassID=@Class_ID AND ClassSubClasses.SubClassID= @SubClass_ID AND ClassSubClasses.StudyingYearID= @year_id) BEGIN UPDATE Students SET StudentName = @Student_Name,GenderID = @Gender_ID,StudentPhone = @Student_Phone WHERE (Students.ID=@Students_ID) if(@Parent_ID = 0) BEGIN INSERT INTO Parents(ParentName,PaPhone) VALUES(@Parent_Name,@Pa_Phone) set @pa_ID=SCOPE_IDENTITY() UPDATE StudentParents SET ParentID =@pa_ID,RelationTypeID=@Relation_ID WHERE StudentID=@Students_ID END else if(@Parent_ID > 0) BEGIN UPDATE [dbo].[Parents] SET [ParentName] = @Parent_Name,[PaPhone] = @Pa_Phone WHERE ID=@Parent_ID UPDATE StudentParents SET ParentID =@Parent_ID,RelationTypeID=@Relation_ID WHERE StudentID=@Students_ID END IF(@class_subclass_id!=null) UPDATE StudentInfoes SET ClassSubClassesID =@class_subclass_id WHERE StudentID=@Students_ID END";
	}
}
