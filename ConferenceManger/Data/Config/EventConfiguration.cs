using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConferenceManger.Data.Config
{
    internal class EventConfiguration : IEntityTypeConfiguration<Entities.Event>
    {
        public void Configure(EntityTypeBuilder<Entities.Event> builder)
        {
            builder.HasKey(e => e.Id);
               
            builder.Property(e => e.Name)
                .HasColumnType("varchar(100)")
                .IsRequired()
                .HasMaxLength(100);


            builder.Property(e => e.StartDate)
                .IsRequired();


            builder.Property(e => e.EndTime)
                .IsRequired();


            builder.Property(e => e.Location)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property<DateTime>("CreatedAt")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();




        }
    
    }
}
