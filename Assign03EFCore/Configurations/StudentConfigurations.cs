using Assign03EFCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign03EFCore.Configurations
{
    internal class StudentConfigurations : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(E => E.Id);
            builder.Property(E => E.FName).HasColumnType("NVARCHAR(50)").IsRequired(true);
            builder.Property(E => E.LName).HasColumnType("NVARCHAR(50)").IsRequired(true);
            builder.Property(E => E.Address).HasColumnType("NVARCHAR(150)").IsRequired(false);
            builder.Property(E => E.Age).IsRequired(true);
            builder.Property(E => E.Dept_Id).IsRequired(true);
            builder.HasOne(x => x.Department).WithMany(c => c.Students)
                .HasForeignKey(p=>p.Dept_Id).OnDelete(DeleteBehavior.NoAction);

        }
    }
}
