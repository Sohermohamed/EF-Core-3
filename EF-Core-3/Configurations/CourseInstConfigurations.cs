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
    public class CourseInstConfigurations : IEntityTypeConfiguration<CourseInst>
    {
        public void Configure(EntityTypeBuilder<CourseInst> Is)
        {
            Is.HasKey(Is => new
            {
                Is.Course_ID,
                Is.Inst_ID
            });
            Is.HasOne(Is => Is.Instructors).WithMany(I => I.courseInsts).HasForeignKey(Is => Is.Inst_ID);   
        }
    }
}
