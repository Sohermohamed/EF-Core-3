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
    public class StudentConfigurations : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> S)
        {
            S.ToTable("Students");
            S.HasKey(S => S.ID);
            S.Property(S => S.FName).HasMaxLength(10).IsRequired();
            S.HasOne(S=>S.Department).WithMany(D=>D.Students).HasForeignKey(S => S.Dept_ID);

        }
    }
}
