using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConferenceManger.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using Microsoft.EntityFrameworkCore.Metadata.Internal;



namespace ConferenceManger.Data.Config
{
    internal class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
    {


        public void Configure(EntityTypeBuilder<Registration> builder)
        {
            builder.HasKey(r => new { r.ParticipantId, r.SessionId });

            builder.Property(r => r.RegistrationDate)
                .HasColumnType("datetime")
                .IsRequired();


            builder.HasOne(r => r.participant)
                .WithMany(p => p.Registrations)
                .HasForeignKey(r => r.ParticipantId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.HasOne(r => r.session)
                .WithMany(s => s.Registrations)
                .HasForeignKey(r => r.SessionId)
                .OnDelete(DeleteBehavior.NoAction);

         


        }
    }
}
