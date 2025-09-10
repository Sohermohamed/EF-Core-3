using EF_Core_1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_3.Configurations
{
    public class StudCourseConfigurations : IEntityTypeConfiguration<StudCourse>
    {
        public void Configure(EntityTypeBuilder<StudCourse> SC)
        {
            SC.HasKey(SC => new 
            { SC.Stud_ID,
              SC.Course_ID
            });
            SC.HasOne(SC => SC.Students).WithMany(S => S.StudCourses).HasForeignKey(SC => SC.Stud_ID);
            SC.HasOne(SC => SC.Course).WithMany(C => C.StudentCourses).HasForeignKey(SC=>SC.Course_ID);
        }
    }
}
