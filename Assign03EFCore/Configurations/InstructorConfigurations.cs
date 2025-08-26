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
    internal class InstructorConfigurations : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.ToTable("Instructors");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasColumnType("NVARCHAR(100)").IsRequired();
            builder.Property(X => X.Salary).HasColumnType("DECIMAL(10,2)").IsRequired();
            builder.HasCheckConstraint("Check_Salary","[Salary]>0");
            builder.Property(X => X.Address).HasColumnType("NVARCHAR(150)").IsRequired(false);
            builder.Property(X=>X.HourRateBonus).HasColumnType("DECIMAL(10,2)")
                .HasDefaultValueSql("0");
            builder.HasCheckConstraint("Check_HourRateBouns", "[HourRateBonus] >= 0");
            builder.Property(X => X.Dept_ID).IsRequired();

        }
    }
}
