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
    public class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> D)
        {
            D.ToTable("Departments");
            D.HasKey(D => D.ID);
            D.Property(D => D.Name).HasMaxLength(50).IsRequired();
            D.HasOne(D => D.Manager).WithOne(I => I.Manage);
        }
    }
}
