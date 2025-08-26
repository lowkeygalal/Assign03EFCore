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
    internal class Stud_Course_Configurations : IEntityTypeConfiguration<Stud_Course>
    {
       
        public void Configure(EntityTypeBuilder<Stud_Course> builder)
        {
            builder.ToTable("Stud_Courses");
            builder.Property(X=>X.Stud_ID).IsRequired();
            builder.Property(X=>X.Course_ID).IsRequired();
            builder.HasCheckConstraint("Check_Grade", "[Grade] BETWEEN 0 AND 100");
            builder.HasKey(x => new {x.Stud_ID,x.Course_ID});
            builder.HasOne(x=>x.Course).WithMany(p=>p.Courses)
                .HasForeignKey(c=>c.Course_ID);
            builder.HasOne(x => x.Student).WithMany(p => p.Students)
                .HasForeignKey(c=>c.Stud_ID).OnDelete(DeleteBehavior.NoAction);


        }
    }
}
