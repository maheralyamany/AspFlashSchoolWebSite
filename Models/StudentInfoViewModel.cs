using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace FlashSchoolWebSite.Models
{
    public class StudentInfoViewModel
    {
        public StudentInfoViewModel(int classID, int subClassID, int parentID, int relationTypeID)
        {
            ClassID = classID;
            SubClassID = subClassID;
            ParentID = parentID;
            RelationTypeID = relationTypeID;
        }
        public StudentInfoViewModel()
        {
        }
        public int ClassID { get; set; }
        public int SubClassID { get; set; }
        public int ParentID { get; set; }
        public int RelationTypeID { get; set; }
    }
}