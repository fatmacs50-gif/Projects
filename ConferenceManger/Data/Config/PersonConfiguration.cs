using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConferenceManger.Data.Config
{
    internal class PersonConfiguration: IEntityTypeConfiguration<Entities.Person>
    {
        public void Configure(EntityTypeBuilder<Entities.Person> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Fname)
                .HasColumnType("varchar(50)")
                .IsRequired()
                .HasMaxLength(50);



            builder.Property(p => p.Lname)
                  .HasColumnType("varchar(50)")
                .IsRequired()
                .HasMaxLength(50);


            builder.Property(p => p.Email)
                  .HasColumnType("varchar(100)")
                .IsRequired()
                .HasMaxLength(100);


            builder.HasDiscriminator<string>("PersonType")
                .HasValue<Entities.Participant>("Partici")
                .HasValue<Entities.Speaker>("Speaker");


            builder.Property("PersonType")
                .HasColumnType("varchar(50)")
                .IsRequired()
                .HasMaxLength(50);


            builder.OwnsOne(p => p.Address, a =>
            {
                a.Property(ad => ad.Street)
                    .HasColumnType("varchar(100)")
                    .IsRequired()
                    .HasMaxLength(100);

                a.Property(ad => ad.City)
                    .HasColumnType("varchar(50)")
                    .IsRequired()
                    .HasMaxLength(50);

                a.Property(ad => ad.State)
                    .HasColumnType("varchar(50)")
                    .IsRequired()
                    .HasMaxLength(50);
            });



        }





    }
}
