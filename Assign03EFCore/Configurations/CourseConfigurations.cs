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
    internal class CourseConfigurations : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Courses");
            builder.HasKey(C=>C.Id);
            builder.Property(C => C.Duration).IsRequired();
            builder.HasCheckConstraint("Check_Duration","[Duration]>0");
            builder.Property(C=>C.Name).HasColumnType("NVARCHAR(100)").IsRequired();
            builder.HasIndex(C => C.Name).IsUnique();
            builder.Property(C => C.Description).HasColumnType("NVARCHAR(255)").IsRequired(false);
            builder.Property(C=>C.Top_ID).IsRequired();
        }
    }
}
