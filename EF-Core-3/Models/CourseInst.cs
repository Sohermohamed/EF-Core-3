using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_1.Models
{
   public class CourseInst
    {
        public int Inst_ID { get; set; }
        public int Course_ID { get; set; }
        public string? Evaluate { get; set; }
        public Instructor Instructors { get; set; }
        public Course Courses { get; set; }
    }
}
