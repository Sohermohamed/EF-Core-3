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
    public class InstructorConfigurations : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> I)
        {
            I.ToTable("Instructors");
            I.HasKey(I => I.ID);
            I.Property(I => I.Name).HasMaxLength(50).IsRequired();
            I.HasOne(I=>I.Department).WithMany(D=>D.Instructors).HasForeignKey(I => I.Dept_ID);
        }
    }
}
