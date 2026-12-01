using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConferenceManger.Data.Config
{
    internal class SpeakerConfiguration : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Entities.Speaker>
    {
        public void Configure(EntityTypeBuilder<Entities.Speaker> builder)
        {
            builder.Property(s => s.Website)
                .HasColumnType("varchar(100)")
                .IsRequired()
                .HasMaxLength(100);


            builder.Property(s => s.Bio)
                .HasColumnType("varchar(500)")
                .IsRequired()
                .HasMaxLength(500);
        }
    
    }
}
