using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_1.Models
{
   public class StudCourse
    {
        public int Stud_ID { get; set; }
        public Student Students { get; set; }
        public int Course_ID { get; set; }
        public Course Course { get; set; }
        public decimal? Grade { get; set; }

    }
}
