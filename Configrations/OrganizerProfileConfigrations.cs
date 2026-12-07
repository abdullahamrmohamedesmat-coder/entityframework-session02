using EFF_Core_session_2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFF_Core_session_2.Configrations
{
    public class OrganizerProfileConfigrations : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
        {

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Bio)
                .HasMaxLength(1000);

            builder.Property(p => p.WebsiteUrl)
                .HasMaxLength(300);

            builder.Property(p => p.LogoUrl)
                .HasMaxLength(500);

            // One-to-One: Profile cannot exist without Organizer
            builder.HasOne(p => p.Organizer)
                .WithOne(o => o.Profile)
                .HasForeignKey<OrganizerProfile>(p => p.organizerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
