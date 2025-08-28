using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FlashSchoolWebSite.Models
{
    public class ClassCourseViewModel
    {
        public int ID { get; set; }
        public int ClassID { get; set; }
        [Display(Name = "courseName", ResourceType = typeof(FlashSchoolWebSite.Views.ClassCourses.Resource))]
        public string CourseName { get; set; }
        [Display(Name = "className", ResourceType = typeof(FlashSchoolWebSite.Views.Classes.Resource))]
        public string ClassName { get; set; }
       
    }
}