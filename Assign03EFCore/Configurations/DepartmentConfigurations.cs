using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assign03EFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assign03EFCore.Configurations
{
    internal class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");
            builder.HasKey(E=>E.Id);
            builder.Property(E => E.Name).HasColumnType("NVARCHAR(100)").IsRequired(true);
            builder.HasIndex(E => E.Name).IsUnique(true);
            builder.Property(E=>E.Ins_ID).IsRequired(false);
            builder.Property(E => E.HiringDate).IsRequired(true).HasColumnType("date");
            builder.HasCheckConstraint("Check_HiringDate", "[HiringDate] <= CAST(GETDATE() AS date)");
            builder.HasMany(x=>x.Instructors).WithOne(p=>p.department).HasForeignKey(c=>c.Dept_ID);


        }
    }
}
