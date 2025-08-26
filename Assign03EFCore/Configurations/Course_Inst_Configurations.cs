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
    internal class Course_Inst_Configurations : IEntityTypeConfiguration<Course_Inst>
    {
        public void Configure(EntityTypeBuilder<Course_Inst> builder)
        {
            builder.ToTable("Course_Insts");
            builder.Property(X=>X.inst_ID).IsRequired();
            builder.Property(X => X.Course_ID).IsRequired();
            builder.HasCheckConstraint("Check_Evaluate", "[Evaluate] BETWEEN 1 AND 10");
            builder.HasKey(x => new {x.Course_ID,x.inst_ID});
            builder.HasOne(x => x.course).WithMany(p=>p.CourseInstructors)
                .HasForeignKey(c=>c.Course_ID).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x=>x.instructor).WithMany(p=>p.Course_Instructors)
                .HasForeignKey(c=>c.inst_ID).OnDelete(DeleteBehavior.NoAction);

        }
    }
}
