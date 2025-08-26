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
    internal class TopicConfigurations : IEntityTypeConfiguration<Topic>
    {
        public void Configure(EntityTypeBuilder<Topic> builder)
        {
            builder.ToTable("Topics");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Name).IsRequired().HasColumnType("NVARCHAR(100)");
            builder.HasIndex(t => t.Name).IsUnique();
            builder.HasMany(x => x.Courses).WithOne(p => p.Topic)
                .HasForeignKey(c=>c.Top_ID).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
