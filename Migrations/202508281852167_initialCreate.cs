namespace FlashSchoolWebSite.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class initialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AbsenceMonths",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        SubClassTeachersID = c.Int(nullable: false),
                        MonthID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.SubClassTeachers", t => t.SubClassTeachersID, cascadeDelete: true)
                .Index(t => t.SubClassTeachersID);
            
            CreateTable(
                "dbo.SubClassTeachers",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ClassSubClassesID = c.Int(nullable: false),
                        TeacherID = c.Int(nullable: false),
                        CoursID = c.Int(nullable: false),
                        TearmID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Cours", t => t.CoursID, cascadeDelete: true)
                .ForeignKey("dbo.Teachers", t => t.TeacherID, cascadeDelete: true)
                .ForeignKey("dbo.ClassSubClasses", t => t.ClassSubClassesID, cascadeDelete: true)
                .ForeignKey("dbo.Tearms", t => t.TearmID, cascadeDelete: true)
                .Index(t => t.ClassSubClassesID)
                .Index(t => t.TeacherID)
                .Index(t => t.CoursID)
                .Index(t => t.TearmID);
            
            CreateTable(
                "dbo.ClassSubClasses",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        SubClassID = c.Int(nullable: false),
                        ClassID = c.Int(nullable: false),
                        StudyingYearID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Classes", t => t.ClassID, cascadeDelete: true)
                .ForeignKey("dbo.StudyingYears", t => t.StudyingYearID, cascadeDelete: true)
                .ForeignKey("dbo.SubClasses", t => t.SubClassID, cascadeDelete: true)
                .Index(t => t.SubClassID)
                .Index(t => t.ClassID)
                .Index(t => t.StudyingYearID);
            
            CreateTable(
                "dbo.Classes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ClassName = c.String(nullable: false),
                        SubClassesCount = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.ClassCourses",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ClassID = c.Int(nullable: false),
                        CoursID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Classes", t => t.ClassID, cascadeDelete: true)
                .ForeignKey("dbo.Cours", t => t.CoursID, cascadeDelete: true)
                .Index(t => t.ClassID)
                .Index(t => t.CoursID);
            
            CreateTable(
                "dbo.Cours",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        CourseNameArabic = c.String(nullable: false),
                        CourseNameEnglish = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.StudentInfoes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        StudentID = c.Int(nullable: false),
                        ClassSubClassesID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.ClassSubClasses", t => t.ClassSubClassesID, cascadeDelete: true)
                .ForeignKey("dbo.Students", t => t.StudentID, cascadeDelete: true)
                .Index(t => t.StudentID)
                .Index(t => t.ClassSubClassesID);
            
            CreateTable(
                "dbo.Students",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        StudentName = c.String(nullable: false),
                        GenderID = c.Int(nullable: false),
                        StudentPhone = c.Long(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Genders", t => t.GenderID, cascadeDelete: true)
                .Index(t => t.GenderID);
            
            CreateTable(
                "dbo.EffortDegrees",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        HomeWorkDegree = c.Double(nullable: false),
                        PresentDegree = c.Double(nullable: false),
                        PaperExamDegree = c.Double(nullable: false),
                        OralExamDegree = c.Double(nullable: false),
                        StudentID = c.Int(nullable: false),
                        DegreeClassID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.DegreeClasses", t => t.DegreeClassID, cascadeDelete: true)
                .ForeignKey("dbo.Students", t => t.StudentID, cascadeDelete: true)
                .Index(t => t.StudentID)
                .Index(t => t.DegreeClassID);
            
            CreateTable(
                "dbo.DegreeClasses",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        DegreesClassifyID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.DegreesClassifies", t => t.DegreesClassifyID, cascadeDelete: true)
                .Index(t => t.DegreesClassifyID);
            
            CreateTable(
                "dbo.DegreesClassifies",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        HomeWorkDegree = c.Int(nullable: false),
                        PresentDegree = c.Int(nullable: false),
                        PaperExamDegree = c.Int(nullable: false),
                        OralExamDegree = c.Int(nullable: false),
                        Description = c.String(),
                        TeacherID = c.Int(nullable: false),
                        MonthID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Months", t => t.MonthID, cascadeDelete: true)
                .ForeignKey("dbo.Teachers", t => t.TeacherID, cascadeDelete: true)
                .Index(t => t.TeacherID)
                .Index(t => t.MonthID);
            
            CreateTable(
                "dbo.Months",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        MonthName = c.String(nullable: false),
                        MonthNameNumber = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.MonthsMarks",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        TotalMonthMark = c.Double(nullable: false),
                        StudentID = c.Int(nullable: false),
                        SubClassTeachersID = c.Int(nullable: false),
                        MonthID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Months", t => t.MonthID, cascadeDelete: true)
                .ForeignKey("dbo.Students", t => t.StudentID, cascadeDelete: true)
                .ForeignKey("dbo.SubClassTeachers", t => t.SubClassTeachersID, cascadeDelete: true)
                .Index(t => t.StudentID)
                .Index(t => t.SubClassTeachersID)
                .Index(t => t.MonthID);
            
            CreateTable(
                "dbo.Teachers",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        EmpNo = c.Long(nullable: false),
                        TeacherName = c.String(nullable: false),
                        TeacherSpicialize = c.String(nullable: false),
                        TeacherPhone = c.Long(nullable: false),
                        Job = c.String(maxLength: 150),
                        ApplicationUser_Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.AspNetUsers", t => t.ApplicationUser_Id)
                .Index(t => t.ApplicationUser_Id);
            
            CreateTable(
                "dbo.AdminTeacherNotifications",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        NotificationID = c.Int(nullable: false),
                        TeacherID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Notifications", t => t.NotificationID, cascadeDelete: true)
                .ForeignKey("dbo.Teachers", t => t.TeacherID, cascadeDelete: true)
                .Index(t => t.NotificationID)
                .Index(t => t.TeacherID);
            
            CreateTable(
                "dbo.Notifications",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Notification1 = c.String(nullable: false),
                        SendingDate = c.DateTime(nullable: false),
                        IsShowed = c.Int(nullable: false),
                        NotificationsTypesID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.NotificationsTypes", t => t.NotificationsTypesID, cascadeDelete: true)
                .Index(t => t.NotificationsTypesID);
            
            CreateTable(
                "dbo.NotificationsTypes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        NotificationType = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.StudentsAbsences",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        StudentAbsenceDate = c.DateTime(nullable: false),
                        StudentID = c.Int(nullable: false),
                        AbsenceTypeID = c.Int(nullable: false),
                        DayID = c.Int(nullable: false),
                        SubClassTeachersID = c.Int(nullable: false),
                        NotificationID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.AbsenceTypes", t => t.AbsenceTypeID, cascadeDelete: true)
                .ForeignKey("dbo.Days", t => t.DayID, cascadeDelete: true)
                .ForeignKey("dbo.Notifications", t => t.NotificationID, cascadeDelete: true)
                .ForeignKey("dbo.Students", t => t.StudentID, cascadeDelete: true)
                .ForeignKey("dbo.SubClassTeachers", t => t.SubClassTeachersID, cascadeDelete: true)
                .Index(t => t.StudentID)
                .Index(t => t.AbsenceTypeID)
                .Index(t => t.DayID)
                .Index(t => t.SubClassTeachersID)
                .Index(t => t.NotificationID);
            
            CreateTable(
                "dbo.AbsenceTypes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        AbsenceTypeName = c.String(nullable: false),
                        AbsenceTypeMessage = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Days",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        DayNameArabic = c.String(nullable: false),
                        DayNameEnglish = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.DayLessons",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        SubClassTeachersID = c.Int(nullable: false),
                        DayID = c.Int(nullable: false),
                        LessonID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Days", t => t.DayID, cascadeDelete: true)
                .ForeignKey("dbo.Lessons", t => t.LessonID, cascadeDelete: true)
                .ForeignKey("dbo.SubClassTeachers", t => t.SubClassTeachersID, cascadeDelete: true)
                .Index(t => t.SubClassTeachersID)
                .Index(t => t.DayID)
                .Index(t => t.LessonID);
            
            CreateTable(
                "dbo.Lessons",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        LessonName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.TeacherParentNotifications",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        SendID = c.Int(nullable: false),
                        ParentID = c.Int(nullable: false),
                        NotificationID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Notifications", t => t.NotificationID, cascadeDelete: true)
                .ForeignKey("dbo.Parents", t => t.ParentID, cascadeDelete: true)
                .Index(t => t.ParentID)
                .Index(t => t.NotificationID);
            
            CreateTable(
                "dbo.Parents",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ParentName = c.String(nullable: false),
                        PaPhone = c.Long(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.StudentParents",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        StudentID = c.Int(nullable: false),
                        ParentID = c.Int(nullable: false),
                        RelationTypeID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Parents", t => t.ParentID, cascadeDelete: true)
                .ForeignKey("dbo.RelationTypes", t => t.RelationTypeID, cascadeDelete: true)
                .ForeignKey("dbo.Students", t => t.StudentID, cascadeDelete: true)
                .Index(t => t.StudentID)
                .Index(t => t.ParentID)
                .Index(t => t.RelationTypeID);
            
            CreateTable(
                "dbo.RelationTypes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        RelationName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.TeacherStudentNotifications",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        SendID = c.Int(nullable: false),
                        StudentID = c.Int(nullable: false),
                        NotificationID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Notifications", t => t.NotificationID, cascadeDelete: true)
                .ForeignKey("dbo.Students", t => t.StudentID, cascadeDelete: true)
                .Index(t => t.StudentID)
                .Index(t => t.NotificationID);
            
            CreateTable(
                "dbo.Genders",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        GenderName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.NoticeIllegals",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        NoticeDate = c.DateTime(nullable: false),
                        NoticeType = c.String(nullable: false),
                        Note = c.String(nullable: false),
                        StudentID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Students", t => t.StudentID, cascadeDelete: true)
                .Index(t => t.StudentID);
            
            CreateTable(
                "dbo.SStudyingStateChanges",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        StudyingState = c.Boolean(nullable: false),
                        UpdeteDate = c.DateTime(nullable: false),
                        StudentID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Students", t => t.StudentID, cascadeDelete: true)
                .Index(t => t.StudentID);
            
            CreateTable(
                "dbo.StudentResultBlocks",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        IsBlocked = c.Boolean(nullable: false),
                        StudentID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Students", t => t.StudentID, cascadeDelete: true)
                .Index(t => t.StudentID);
            
            CreateTable(
                "dbo.TearmDegrees",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Degree = c.Double(nullable: false),
                        Monthresultant = c.Double(nullable: false),
                        StudentID = c.Int(nullable: false),
                        TearmDegreesBlockID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Students", t => t.StudentID, cascadeDelete: true)
                .ForeignKey("dbo.TearmDegreesBlocks", t => t.TearmDegreesBlockID, cascadeDelete: true)
                .Index(t => t.StudentID)
                .Index(t => t.TearmDegreesBlockID);
            
            CreateTable(
                "dbo.TearmDegreesBlocks",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ResultBlockState = c.Boolean(nullable: false),
                        SubClassTeachersID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.SubClassTeachers", t => t.SubClassTeachersID, cascadeDelete: true)
                .Index(t => t.SubClassTeachersID);
            
            CreateTable(
                "dbo.StudyingYears",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        StudyingYearName = c.String(nullable: false),
                        ISCurrentStudyingYear = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.SchoolNews",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        NewsTitle = c.String(nullable: false),
                        NewsSubject = c.String(nullable: false),
                        NewsLogo = c.String(),
                        NewsDate = c.String(),
                        StudyingYearID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.StudyingYears", t => t.StudyingYearID, cascadeDelete: true)
                .Index(t => t.StudyingYearID);
            
            CreateTable(
                "dbo.SubClasses",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        SubClassName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Tearms",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        TearmName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.GenaralNotifications",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        NotificationTitle = c.String(nullable: false),
                        NotificationContent = c.String(nullable: false),
                        SendingDate = c.DateTime(nullable: false),
                        ExpDate = c.DateTime(nullable: false),
                        RoleID = c.Int(nullable: false),
                        Role_Id = c.String(maxLength: 128),
                        ApplicationUser_Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.AspNetRoles", t => t.Role_Id)
                .ForeignKey("dbo.AspNetUsers", t => t.ApplicationUser_Id)
                .Index(t => t.Role_Id)
                .Index(t => t.ApplicationUser_Id);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.SchoolInfoes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        SchoolName = c.String(nullable: false),
                        SchoolPhone = c.Int(nullable: false),
                        SchoolLogo = c.String(),
                        SchoolAddress = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        UserType = c.String(),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Teachers", "ApplicationUser_Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.GenaralNotifications", "ApplicationUser_Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.GenaralNotifications", "Role_Id", "dbo.AspNetRoles");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.SubClassTeachers", "TearmID", "dbo.Tearms");
            DropForeignKey("dbo.SubClassTeachers", "ClassSubClassesID", "dbo.ClassSubClasses");
            DropForeignKey("dbo.ClassSubClasses", "SubClassID", "dbo.SubClasses");
            DropForeignKey("dbo.SchoolNews", "StudyingYearID", "dbo.StudyingYears");
            DropForeignKey("dbo.ClassSubClasses", "StudyingYearID", "dbo.StudyingYears");
            DropForeignKey("dbo.TearmDegrees", "TearmDegreesBlockID", "dbo.TearmDegreesBlocks");
            DropForeignKey("dbo.TearmDegreesBlocks", "SubClassTeachersID", "dbo.SubClassTeachers");
            DropForeignKey("dbo.TearmDegrees", "StudentID", "dbo.Students");
            DropForeignKey("dbo.StudentResultBlocks", "StudentID", "dbo.Students");
            DropForeignKey("dbo.StudentInfoes", "StudentID", "dbo.Students");
            DropForeignKey("dbo.SStudyingStateChanges", "StudentID", "dbo.Students");
            DropForeignKey("dbo.NoticeIllegals", "StudentID", "dbo.Students");
            DropForeignKey("dbo.Students", "GenderID", "dbo.Genders");
            DropForeignKey("dbo.EffortDegrees", "StudentID", "dbo.Students");
            DropForeignKey("dbo.EffortDegrees", "DegreeClassID", "dbo.DegreeClasses");
            DropForeignKey("dbo.SubClassTeachers", "TeacherID", "dbo.Teachers");
            DropForeignKey("dbo.DegreesClassifies", "TeacherID", "dbo.Teachers");
            DropForeignKey("dbo.AdminTeacherNotifications", "TeacherID", "dbo.Teachers");
            DropForeignKey("dbo.TeacherStudentNotifications", "StudentID", "dbo.Students");
            DropForeignKey("dbo.TeacherStudentNotifications", "NotificationID", "dbo.Notifications");
            DropForeignKey("dbo.TeacherParentNotifications", "ParentID", "dbo.Parents");
            DropForeignKey("dbo.StudentParents", "StudentID", "dbo.Students");
            DropForeignKey("dbo.StudentParents", "RelationTypeID", "dbo.RelationTypes");
            DropForeignKey("dbo.StudentParents", "ParentID", "dbo.Parents");
            DropForeignKey("dbo.TeacherParentNotifications", "NotificationID", "dbo.Notifications");
            DropForeignKey("dbo.StudentsAbsences", "SubClassTeachersID", "dbo.SubClassTeachers");
            DropForeignKey("dbo.StudentsAbsences", "StudentID", "dbo.Students");
            DropForeignKey("dbo.StudentsAbsences", "NotificationID", "dbo.Notifications");
            DropForeignKey("dbo.StudentsAbsences", "DayID", "dbo.Days");
            DropForeignKey("dbo.DayLessons", "SubClassTeachersID", "dbo.SubClassTeachers");
            DropForeignKey("dbo.DayLessons", "LessonID", "dbo.Lessons");
            DropForeignKey("dbo.DayLessons", "DayID", "dbo.Days");
            DropForeignKey("dbo.StudentsAbsences", "AbsenceTypeID", "dbo.AbsenceTypes");
            DropForeignKey("dbo.Notifications", "NotificationsTypesID", "dbo.NotificationsTypes");
            DropForeignKey("dbo.AdminTeacherNotifications", "NotificationID", "dbo.Notifications");
            DropForeignKey("dbo.MonthsMarks", "SubClassTeachersID", "dbo.SubClassTeachers");
            DropForeignKey("dbo.MonthsMarks", "StudentID", "dbo.Students");
            DropForeignKey("dbo.MonthsMarks", "MonthID", "dbo.Months");
            DropForeignKey("dbo.DegreesClassifies", "MonthID", "dbo.Months");
            DropForeignKey("dbo.DegreeClasses", "DegreesClassifyID", "dbo.DegreesClassifies");
            DropForeignKey("dbo.StudentInfoes", "ClassSubClassesID", "dbo.ClassSubClasses");
            DropForeignKey("dbo.ClassSubClasses", "ClassID", "dbo.Classes");
            DropForeignKey("dbo.SubClassTeachers", "CoursID", "dbo.Cours");
            DropForeignKey("dbo.ClassCourses", "CoursID", "dbo.Cours");
            DropForeignKey("dbo.ClassCourses", "ClassID", "dbo.Classes");
            DropForeignKey("dbo.AbsenceMonths", "SubClassTeachersID", "dbo.SubClassTeachers");
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.GenaralNotifications", new[] { "ApplicationUser_Id" });
            DropIndex("dbo.GenaralNotifications", new[] { "Role_Id" });
            DropIndex("dbo.SchoolNews", new[] { "StudyingYearID" });
            DropIndex("dbo.TearmDegreesBlocks", new[] { "SubClassTeachersID" });
            DropIndex("dbo.TearmDegrees", new[] { "TearmDegreesBlockID" });
            DropIndex("dbo.TearmDegrees", new[] { "StudentID" });
            DropIndex("dbo.StudentResultBlocks", new[] { "StudentID" });
            DropIndex("dbo.SStudyingStateChanges", new[] { "StudentID" });
            DropIndex("dbo.NoticeIllegals", new[] { "StudentID" });
            DropIndex("dbo.TeacherStudentNotifications", new[] { "NotificationID" });
            DropIndex("dbo.TeacherStudentNotifications", new[] { "StudentID" });
            DropIndex("dbo.StudentParents", new[] { "RelationTypeID" });
            DropIndex("dbo.StudentParents", new[] { "ParentID" });
            DropIndex("dbo.StudentParents", new[] { "StudentID" });
            DropIndex("dbo.TeacherParentNotifications", new[] { "NotificationID" });
            DropIndex("dbo.TeacherParentNotifications", new[] { "ParentID" });
            DropIndex("dbo.DayLessons", new[] { "LessonID" });
            DropIndex("dbo.DayLessons", new[] { "DayID" });
            DropIndex("dbo.DayLessons", new[] { "SubClassTeachersID" });
            DropIndex("dbo.StudentsAbsences", new[] { "NotificationID" });
            DropIndex("dbo.StudentsAbsences", new[] { "SubClassTeachersID" });
            DropIndex("dbo.StudentsAbsences", new[] { "DayID" });
            DropIndex("dbo.StudentsAbsences", new[] { "AbsenceTypeID" });
            DropIndex("dbo.StudentsAbsences", new[] { "StudentID" });
            DropIndex("dbo.Notifications", new[] { "NotificationsTypesID" });
            DropIndex("dbo.AdminTeacherNotifications", new[] { "TeacherID" });
            DropIndex("dbo.AdminTeacherNotifications", new[] { "NotificationID" });
            DropIndex("dbo.Teachers", new[] { "ApplicationUser_Id" });
            DropIndex("dbo.MonthsMarks", new[] { "MonthID" });
            DropIndex("dbo.MonthsMarks", new[] { "SubClassTeachersID" });
            DropIndex("dbo.MonthsMarks", new[] { "StudentID" });
            DropIndex("dbo.DegreesClassifies", new[] { "MonthID" });
            DropIndex("dbo.DegreesClassifies", new[] { "TeacherID" });
            DropIndex("dbo.DegreeClasses", new[] { "DegreesClassifyID" });
            DropIndex("dbo.EffortDegrees", new[] { "DegreeClassID" });
            DropIndex("dbo.EffortDegrees", new[] { "StudentID" });
            DropIndex("dbo.Students", new[] { "GenderID" });
            DropIndex("dbo.StudentInfoes", new[] { "ClassSubClassesID" });
            DropIndex("dbo.StudentInfoes", new[] { "StudentID" });
            DropIndex("dbo.ClassCourses", new[] { "CoursID" });
            DropIndex("dbo.ClassCourses", new[] { "ClassID" });
            DropIndex("dbo.ClassSubClasses", new[] { "StudyingYearID" });
            DropIndex("dbo.ClassSubClasses", new[] { "ClassID" });
            DropIndex("dbo.ClassSubClasses", new[] { "SubClassID" });
            DropIndex("dbo.SubClassTeachers", new[] { "TearmID" });
            DropIndex("dbo.SubClassTeachers", new[] { "CoursID" });
            DropIndex("dbo.SubClassTeachers", new[] { "TeacherID" });
            DropIndex("dbo.SubClassTeachers", new[] { "ClassSubClassesID" });
            DropIndex("dbo.AbsenceMonths", new[] { "SubClassTeachersID" });
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.SchoolInfoes");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.GenaralNotifications");
            DropTable("dbo.Tearms");
            DropTable("dbo.SubClasses");
            DropTable("dbo.SchoolNews");
            DropTable("dbo.StudyingYears");
            DropTable("dbo.TearmDegreesBlocks");
            DropTable("dbo.TearmDegrees");
            DropTable("dbo.StudentResultBlocks");
            DropTable("dbo.SStudyingStateChanges");
            DropTable("dbo.NoticeIllegals");
            DropTable("dbo.Genders");
            DropTable("dbo.TeacherStudentNotifications");
            DropTable("dbo.RelationTypes");
            DropTable("dbo.StudentParents");
            DropTable("dbo.Parents");
            DropTable("dbo.TeacherParentNotifications");
            DropTable("dbo.Lessons");
            DropTable("dbo.DayLessons");
            DropTable("dbo.Days");
            DropTable("dbo.AbsenceTypes");
            DropTable("dbo.StudentsAbsences");
            DropTable("dbo.NotificationsTypes");
            DropTable("dbo.Notifications");
            DropTable("dbo.AdminTeacherNotifications");
            DropTable("dbo.Teachers");
            DropTable("dbo.MonthsMarks");
            DropTable("dbo.Months");
            DropTable("dbo.DegreesClassifies");
            DropTable("dbo.DegreeClasses");
            DropTable("dbo.EffortDegrees");
            DropTable("dbo.Students");
            DropTable("dbo.StudentInfoes");
            DropTable("dbo.Cours");
            DropTable("dbo.ClassCourses");
            DropTable("dbo.Classes");
            DropTable("dbo.ClassSubClasses");
            DropTable("dbo.SubClassTeachers");
            DropTable("dbo.AbsenceMonths");
        }
    }
}
