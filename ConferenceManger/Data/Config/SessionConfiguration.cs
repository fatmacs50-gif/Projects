using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace ConferenceManger.Data.Config
{
    internal class SessionConfiguration : IEntityTypeConfiguration<Entities.Session>
    {
        public void Configure(EntityTypeBuilder<Entities.Session> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Title)
                .HasColumnType("varchar(100)")
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(s => s.DateTime)
                .IsRequired();
            builder.Property(s => s.Room)
                .IsRequired();
            //FK

            builder.HasOne(s => s.Event)
                .WithMany(e => e.Sessions)
                .HasForeignKey(s => s.EventId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();  


            builder.HasOne(s => s.Speaker)
                .WithMany(sp => sp.Sessions)
                .HasForeignKey(s => s.SpeakerId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();  
        }
    
    }
}
