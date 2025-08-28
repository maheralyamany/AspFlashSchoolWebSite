using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FlashSchoolWebSite.Models
{
    public class StudentViewModel
    {
        public Student Students { get; set; }
        public Parent Parents { get; set; }
        public StudentViewModel()
        {
            Students = new Student();
            Parents = new Parent();
        }
    }
}