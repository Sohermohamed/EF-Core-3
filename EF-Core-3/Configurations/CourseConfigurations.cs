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
    public class CourseConfigurations : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> C)
        {
            C.ToTable("Courses");
            C.HasKey(C => C.ID);
            C.Property(C => C.Name).HasMaxLength(50).IsRequired();
            C.HasOne(C => C.Topic).WithMany(T => T.Courses).HasForeignKey(c=>c.Top_ID);
        }
    }
}
